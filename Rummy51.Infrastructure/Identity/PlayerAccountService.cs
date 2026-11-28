using Microsoft.AspNetCore.Identity;
using Rummy51.Application.Authentication;
using Rummy51.Application.Authentication.Login;
using Rummy51.Application.Authentication.Register;
using Rummy51.Application.Common;
using Rummy51.Domain.Entities;

namespace Rummy51.Infrastructure.Identity;

internal sealed class PlayerAccountService(
    UserManager<Player> userManager,
    SignInManager<Player> signInManager,
    PlayerSignIn signIn,
    UnknownAddressLockout unknownAddresses,
    TimeProvider timeProvider) : IPlayerAccountService
{
    public async Task<Result<PlayerSummary>> RegisterAsync(
        RegisterPlayerRequest request,
        CancellationToken cancellationToken = default)
    {
        var player = NewPlayer(request);

        // CreateAsync hashes the password and enforces the configured rules;
        // it also reports a taken email, so no pre-check is needed.
        var created = await userManager.CreateAsync(player, request.Password);

        return created.Succeeded
            ? Result<PlayerSummary>.Success(PlayerSignIn.Summarise(player))
            : RegistrationFailure(created.Errors);
    }

    public async Task<Result<PlayerSummary>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var player = await userManager.FindByEmailAsync(request.Email);

        if (player is null)
        {
            return unknownAddresses.IsLockedOutAfterFailure(request.Email)
                ? TooManyAttempts
                : InvalidCredentials;
        }

        var attempt = await signInManager.CheckPasswordSignInAsync(
            player,
            request.Password,
            lockoutOnFailure: true);

        if (!attempt.Succeeded)
        {
            return RejectionFor(attempt);
        }

        await signIn.IssueAsync(player, request.RememberMe);

        return Result<PlayerSummary>.Success(PlayerSignIn.Summarise(player));
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();

    public async Task<PlayerSummary?> GetCurrentPlayerAsync()
    {
        var principal = signInManager.Context.User;

        if (principal.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        // Read back rather than trust the cookie's claims: the display name may
        // have changed, and the account may have been removed since sign-in.
        var player = await userManager.GetUserAsync(principal);

        return player is null ? null : PlayerSignIn.Summarise(player);
    }

    public async Task<PlayerSummary?> FindPlayerAsync(Guid playerId)
    {
        var player = await userManager.FindByIdAsync(playerId.ToString());

        return player is null ? null : PlayerSignIn.Summarise(player);
    }

    private Player NewPlayer(RegisterPlayerRequest request) => new()
    {
        // Version 7 is time-ordered, which keeps the primary key index from
        // fragmenting the way random GUIDs do.
        Id = Guid.CreateVersion7(),
        UserName = request.Email,
        Email = request.Email,
        // Nothing sends mail yet, so an unconfirmed address could never become
        // confirmed. Revisit when there is a mail sender.
        EmailConfirmed = true,
        DisplayName = request.DisplayName,
        CreatedAt = timeProvider.GetUtcNow()
    };

    private Result<PlayerSummary> RegistrationFailure(IEnumerable<IdentityError> errors)
    {
        var reported = errors.ToArray();

        // A taken address and a weak password arrive through the same channel,
        // but they are not the same answer to the caller.
        var taken = reported.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName");

        // UserName is a copy of Email, so one taken address is reported twice.
        var deduplicated = taken
            ? reported.Where(e => e.Code != "DuplicateUserName")
            : reported;

        return Result<PlayerSummary>.Fail(
            taken ? FailureKind.Conflict : FailureKind.Validation,
            IdentityErrors.From(deduplicated, userManager.Options.Password));
    }

    // An unknown address answers as a wrong password does, and is locked out
    // as an account is: telling them apart reveals which addresses are
    // registered. So a lockout says neither "account" nor for how long.
    private static Result<PlayerSummary> RejectionFor(SignInResult attempt) =>
        attempt switch
        {
            { IsLockedOut: true } => TooManyAttempts,
            { IsNotAllowed: true } => Result<PlayerSummary>.Fail(
                FailureKind.Unauthorized,
                new Error("LoginNotAllowed")),
            _ => InvalidCredentials
        };

    private static Result<PlayerSummary> InvalidCredentials =>
        Result<PlayerSummary>.Fail(FailureKind.Unauthorized, new Error("InvalidCredentials"));

    private static Result<PlayerSummary> TooManyAttempts =>
        Result<PlayerSummary>.Fail(FailureKind.TooManyRequests, new Error("TooManyRequests"));
}
