namespace Rummy51.Server.RateLimiting;

/// <summary>The <c>RateLimits</c> section: what one address may ask, and how often.</summary>
internal sealed class RateLimitSettings
{
    public const string Section = "RateLimits";

    public Allowance Registration { get; init; } = new();

    public Allowance SignIn { get; init; } = new();

    public sealed class Allowance
    {
        public int PermitLimit { get; init; }

        public int WindowMinutes { get; init; }

        public bool IsUsable => PermitLimit > 0 && WindowMinutes > 0;
    }
}
