using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Rummy51.Infrastructure;
using Rummy51.Infrastructure.Persistence;
using Rummy51.Server.Authentication;
using Rummy51.Server.Errors;
using Rummy51.Server.Hubs;
using Rummy51.Server.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Enums cross as their names here for the same reason they do over SignalR
// below: a client switching on "uploaded" keeps working when a value is
// inserted above it.
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.IsDevelopment());
builder.Services.AddCookieAuthentication(builder.Configuration);
builder.Services.AddAccountRateLimits(builder.Configuration);
builder.Services.AddSignalR().AddJsonProtocol(options =>
    // Enums cross as their names, not their ordinals: a client switching on
    // "inGame" keeps working when a value is inserted above it.
    options.PayloadSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));

// Told by both a player's move and the clock running out, so it is one
// thing they share rather than two that have to agree.
builder.Services.AddSingleton<TableNews>();
builder.Services.AddHostedService<TurnClock>();
builder.Services.AddHostedService<GameRecorder>();

// Behind Caddy, which ends TLS and forwards plain HTTP: unless the scheme it
// was asked in is believed, UseHttpsRedirection answers every request with a
// redirect back to Caddy, for ever.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    // Caddy's address is whatever Docker hands its container, so it cannot be
    // named here. Believing any sender is safe only while this application
    // publishes no port of its own and Caddy is the one thing that reaches it.
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Model binding rejects a request before any of our code runs, so its reply is
// reshaped here into the same payload the rest of the API returns. Each rule in
// the request types carries a code as its ErrorMessage, which is what surfaces.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context => ApiProblem.Result(
        context.HttpContext,
        StatusCodes.Status400BadRequest,
        "ValidationFailed",
        ModelStateErrors.From(context.ModelState));
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// On only where the application is deployed. A developer runs
// `dotnet ef database update`, and the suite that boots this pipeline has no
// database to reach.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await app.Services.MigrateDatabaseAsync();
}

app.UseForwardedHeaders();
app.UseExceptionHandler();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // AddOpenApi/MapOpenApi generate the document; Swashbuckle only renders it.
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Rummy51 API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Counts by address, so it has to come after UseForwardedHeaders: before it,
// every request is Caddy's and every player would share one count.
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<LobbyHub>(LobbyHub.Route);

app.MapFallbackToFile("/index.html");

app.Run();
