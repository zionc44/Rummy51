using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Rummy51.Infrastructure.Identity;

/// <summary>
/// Identity locks an account after so many wrong passwords and an address
/// with no account behind it has nothing to lock, so the try that locked one
/// would tell a registered address from an unregistered one. Counted here, to
/// Identity's own threshold and for its own time, the two answer alike.
/// </summary>
internal sealed class UnknownAddressLockout(
    IMemoryCache cache,
    ILookupNormalizer normalizer,
    IOptions<IdentityOptions> identity,
    TimeProvider time)
{
    // Identity never forgets a failure until a sign-in succeeds, which no
    // unknown address can do. A day keeps the count from growing for ever,
    // and a prober slower than that is the gap this leaves.
    private static readonly TimeSpan Remembered = TimeSpan.FromDays(1);

    /// <summary>
    /// Counts one more wrong password at the address, and says whether it now
    /// stands locked - on the failure that reaches the threshold, as Identity
    /// answers, and on every one until the lockout runs out.
    /// </summary>
    public bool IsLockedOutAfterFailure(string address)
    {
        var lockout = identity.Value.Lockout;
        var key = (nameof(UnknownAddressLockout), normalizer.NormalizeEmail(address));
        var count = cache.GetOrCreate(key, entry =>
        {
            entry.SlidingExpiration = Remembered;
            return new Count();
        })!;

        lock (count)
        {
            var now = time.GetUtcNow();

            if (count.LockedUntil > now)
            {
                return true;
            }

            if (++count.Failures < lockout.MaxFailedAccessAttempts)
            {
                return false;
            }

            count.Failures = 0;
            count.LockedUntil = now + lockout.DefaultLockoutTimeSpan;
            return true;
        }
    }

    private sealed class Count
    {
        public int Failures { get; set; }

        public DateTimeOffset LockedUntil { get; set; }
    }
}
