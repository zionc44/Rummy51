using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Rummy51.Application.Common;
using Rummy51.Server.Errors;

namespace Rummy51.Server.RateLimiting;

/// <summary>
/// Creating an account cannot ask for a credential, so how often one address
/// may try is the whole of what stands between it and a bot. Signing in with
/// a password is counted apart: the account lockout already stops guessing at
/// one account, and this stops guessing at many from one place.
/// </summary>
internal static class AccountRateLimits
{
    public const string Registration = "registration";
    public const string SignIn = "sign-in";

    private const string TooManyRequests = "TooManyRequests";

    public static IServiceCollection AddAccountRateLimits(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<RateLimitSettings>()
            .Bind(configuration.GetSection(RateLimitSettings.Section))
            .Validate(settings => settings.Registration.IsUsable && settings.SignIn.IsUsable,
                $"Every allowance under {RateLimitSettings.Section} needs a PermitLimit and a WindowMinutes above zero.")
            .ValidateOnStart();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = AnswerAsync;
            options.AddPolicy(Registration, context => PerAddress(context, settings => settings.Registration));
            options.AddPolicy(SignIn, context => PerAddress(context, settings => settings.SignIn));
        });

        return services;
    }

    private static RateLimitPartition<string> PerAddress(
        HttpContext context,
        Func<RateLimitSettings, RateLimitSettings.Allowance> allowanceOf)
    {
        // Kestrel always knows the address, and behind Caddy it is the one the
        // forwarded headers put there. Only the test host has none, and a
        // single bucket shared by every request it makes would trip suites
        // that have nothing to do with this.
        var address = context.Connection.RemoteIpAddress;
        if (address is null)
        {
            return RateLimitPartition.GetNoLimiter(string.Empty);
        }

        var allowance = allowanceOf(
            context.RequestServices.GetRequiredService<IOptionsMonitor<RateLimitSettings>>().CurrentValue);

        return RateLimitPartition.GetFixedWindowLimiter(AddressBlock.Of(address), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = allowance.PermitLimit,
            Window = TimeSpan.FromMinutes(allowance.WindowMinutes),
            QueueLimit = 0
        });
    }

    private static async ValueTask AnswerAsync(OnRejectedContext rejected, CancellationToken cancellationToken)
    {
        var context = rejected.HttpContext;

        if (rejected.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.Response.Headers.RetryAfter =
                ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
        }

        var problem = ApiProblem.Create(
            context, StatusCodes.Status429TooManyRequests, TooManyRequests, [new Error(TooManyRequests)]);

        await context.Response.WriteAsJsonAsync(
            problem, options: null, ApiProblem.ProblemJson, cancellationToken);
    }
}
