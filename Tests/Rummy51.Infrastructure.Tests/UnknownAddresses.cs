using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Rummy51.Infrastructure.Identity;

namespace Rummy51.Infrastructure.Tests;

/// <summary>
/// An address nobody registered has to be locked out exactly when an account
/// would be, or the try that locks one says which addresses are registered.
/// The numbers are Identity's own, read rather than repeated.
/// </summary>
public class UnknownAddresses
{
    private const string Somebody = "somebody@example.test";

    private readonly FakeTimeProvider clock = new();
    private readonly LockoutOptions identity = new IdentityOptions().Lockout;
    private readonly UnknownAddressLockout lockout;

    public UnknownAddresses() =>
        lockout = new UnknownAddressLockout(
            new MemoryCache(new MemoryCacheOptions()),
            new UpperInvariantLookupNormalizer(),
            Options.Create(new IdentityOptions()),
            clock);

    [Fact]
    public void Are_locked_out_on_the_failure_that_locks_an_account_and_not_before()
    {
        var answers = Enumerable.Range(0, identity.MaxFailedAccessAttempts)
            .Select(_ => lockout.IsLockedOutAfterFailure(Somebody))
            .ToArray();

        Assert.All(answers[..^1], Assert.False);
        Assert.True(answers[^1]);
    }

    [Fact]
    public void And_stay_locked_out_for_as_long_as_one_would()
    {
        LockOut(Somebody);

        clock.Advance(identity.DefaultLockoutTimeSpan - TimeSpan.FromSeconds(1));

        Assert.True(lockout.IsLockedOutAfterFailure(Somebody));
    }

    /// <summary>Identity starts counting again from nothing once a lockout runs out.</summary>
    [Fact]
    public void Then_count_afresh()
    {
        LockOut(Somebody);

        clock.Advance(identity.DefaultLockoutTimeSpan);

        Assert.False(lockout.IsLockedOutAfterFailure(Somebody));
    }

    [Fact]
    public void Written_in_other_capitals_is_the_same_address()
    {
        LockOut("Somebody@Example.TEST");

        Assert.True(lockout.IsLockedOutAfterFailure(Somebody));
    }

    [Fact]
    public void Another_address_is_counted_on_its_own()
    {
        LockOut(Somebody);

        Assert.False(lockout.IsLockedOutAfterFailure("anybody@example.test"));
    }

    private void LockOut(string address)
    {
        for (var failure = 0; failure < identity.MaxFailedAccessAttempts; failure++)
        {
            lockout.IsLockedOutAfterFailure(address);
        }
    }
}
