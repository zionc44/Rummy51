using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Rummy51.Server.Tests;

/// <summary>
/// Creating an account asks for no credential, and the site is public, so
/// how often one address may knock is the whole of what keeps bots out.
/// Each test boots a host of its own with two knocks allowed, since a count
/// is state and one test's knocks would be the next test's refusal.
/// </summary>
public class AtTheDoor(TheServer server) : IClassFixture<TheServer>
{
    private const string Register = "/api/auth/register";
    private const string Login = "/api/auth/login";
    private const string Somebody = "203.0.113.7";

    private readonly WebApplicationFactory<Program> host = server.WithWebHostBuilder(builder =>
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["RateLimits:Registration:PermitLimit"] = "2",
                ["RateLimits:SignIn:PermitLimit"] = "2"
            })));

    [Fact]
    public async Task A_third_registration_from_one_address_is_refused()
    {
        Assert.Equal(HttpStatusCode.Created, (await Knocking(Register, Somebody)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await Knocking(Register, Somebody)).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await Knocking(Register, Somebody)).StatusCode);
    }

    [Fact]
    public async Task So_is_a_third_sign_in()
    {
        await Knocking(Login, Somebody);
        await Knocking(Login, Somebody);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await Knocking(Login, Somebody)).StatusCode);
    }

    [Fact]
    public async Task The_refusal_is_the_one_shape_every_failure_takes()
    {
        await Knocking(Register, Somebody);
        await Knocking(Register, Somebody);

        var refused = await Knocking(Register, Somebody);
        var answer = await Answered.Of(refused);

        Assert.Equal("application/problem+json", answer.MediaType);
        Assert.Equal("TooManyRequests", answer.Title);
        Assert.Equal(["TooManyRequests"], answer.Codes);
        Assert.Empty(answer.Errors[0].Parameters);
        Assert.NotNull(answer.TraceId);
        Assert.NotNull(refused.Headers.RetryAfter);
    }

    /// <summary>
    /// Counted per address the forwarded headers name. Counted before they are
    /// believed, the tests above fail instead: the test host has no address of
    /// its own, and a request without one is not counted at all.
    /// </summary>
    [Fact]
    public async Task Another_address_still_gets_in()
    {
        await Knocking(Register, Somebody);
        await Knocking(Register, Somebody);

        Assert.Equal(HttpStatusCode.Created, (await Knocking(Register, "198.51.100.23")).StatusCode);
    }

    /// <summary>
    /// Whoever holds an IPv6 address holds the /64 around it and can take any
    /// address in it, so counting addresses would count nobody.
    /// </summary>
    [Fact]
    public async Task Every_ipv6_address_in_one_64_is_the_same_knocker()
    {
        await Knocking(Register, "2001:db8:1:2::1");
        await Knocking(Register, "2001:db8:1:2:aaaa:bbbb:cccc:dddd");

        Assert.Equal(HttpStatusCode.TooManyRequests, (await Knocking(Register, "2001:db8:1:2::ffff")).StatusCode);
    }

    [Fact]
    public async Task While_the_next_64_is_somebody_else()
    {
        await Knocking(Register, "2001:db8:1:2::1");
        await Knocking(Register, "2001:db8:1:2::2");

        Assert.Equal(HttpStatusCode.Created, (await Knocking(Register, "2001:db8:1:3::1")).StatusCode);
    }

    [Fact]
    public async Task An_ipv4_address_written_as_ipv6_is_still_itself()
    {
        await Knocking(Register, Somebody);
        await Knocking(Register, $"::ffff:{Somebody}");

        Assert.Equal(HttpStatusCode.TooManyRequests, (await Knocking(Register, Somebody)).StatusCode);
    }

    [Fact]
    public async Task Registering_and_signing_in_are_counted_apart()
    {
        await Knocking(Register, Somebody);
        await Knocking(Register, Somebody);

        Assert.Equal(HttpStatusCode.OK, (await Knocking(Login, Somebody)).StatusCode);
    }

    private async Task<HttpResponseMessage> Knocking(string path, string from)
    {
        using var caller = host.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = Answered.Sent(
                """{ "email": "somebody@example.test", "password": "a password", "displayName": "Somebody" }""")
        };
        request.Headers.Add("X-Forwarded-For", from);

        return await caller.SendAsync(request);
    }
}
