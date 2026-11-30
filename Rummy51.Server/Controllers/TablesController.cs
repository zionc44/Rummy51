using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Rummy51.Application.Authentication;
using Rummy51.Application.Common;
using Rummy51.Application.Tables;
using Rummy51.Server.Errors;
using Rummy51.Server.Hubs;

namespace Rummy51.Server.Controllers;

/// <summary>
/// Opening, joining and leaving a table. The answer goes to whoever asked;
/// everyone else hears about it over the lobby's connection, because a seat
/// changing hands changes what every other player is looking at.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TablesController(
    ITables tables,
    IPlayerAccountService accounts,
    IHubContext<LobbyHub> lobby,
    TableNews news) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LobbyTable>>(StatusCodes.Status200OK)]
    public IActionResult All() => Ok(tables.All());

    [HttpGet("{tableId:guid}")]
    [ProducesResponseType<LobbyTable>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult One(Guid tableId)
    {
        var table = tables.Find(tableId);

        return table is null ? NotFound() : Ok(table);
    }

    [HttpPost]
    [ProducesResponseType<LobbyTable>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Open(CreateTableRequest request)
    {
        if (await accounts.GetCurrentPlayerAsync() is not { } player)
        {
            return Unauthorized();
        }

        var result = tables.Open(request, player);

        if (!result.IsSuccess)
        {
            return this.Failure(result);
        }

        await AnnounceAsync();

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPost("{tableId:guid}/join")]
    [ProducesResponseType<LobbyTable>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Join(Guid tableId)
    {
        if (await accounts.GetCurrentPlayerAsync() is not { } player)
        {
            return Unauthorized();
        }

        var result = tables.Join(tableId, player);

        if (!result.IsSuccess)
        {
            return this.Failure(result);
        }

        await AnnounceAsync();

        // Taking the last seat starts the hand, and whoever is already
        // watching this table has to be told.
        await TellTheTableAsync(tableId);

        return Ok(result.Value);
    }

    /// <summary>
    /// The cutter chose where to cut. The card there becomes the finishing
    /// card, and the one after it is the first that will be dealt.
    /// </summary>
    [HttpPost("{tableId:guid}/cut")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Cut(Guid tableId, CutRequest request) =>
        MoveAsync(tableId, playerId => tables.CutDeck(tableId, playerId, request.Position));

    /// <summary>
    /// The first half of a turn: a card off the stock, or the one the player
    /// before threw away.
    /// </summary>
    [HttpPost("{tableId:guid}/draw")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Draw(Guid tableId, DrawRequest request) =>
        MoveAsync(tableId, playerId => tables.Draw(tableId, playerId, request.From));

    /// <summary>Cards onto the table, which happens between the two halves.</summary>
    [HttpPost("{tableId:guid}/meld")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Meld(Guid tableId, MeldRequest request) =>
        MoveAsync(tableId, playerId => tables.LayDown(tableId, playerId, request.CardIds));

    /// <summary>Rules 12.1, 12.2.</summary>
    [HttpPost("{tableId:guid}/redeal")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> OfferARedeal(Guid tableId) =>
        MoveAsync(tableId, playerId => tables.OfferARedeal(tableId, playerId));

    /// <summary>Rules 12.9 and 12.10.</summary>
    [HttpPost("{tableId:guid}/redeal/force")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> ForceARedeal(Guid tableId, ForceRequest request) =>
        MoveAsync(tableId, playerId => tables.ForceARedeal(tableId, playerId, request.AtOnce));

    /// <summary>Rule 12.3.</summary>
    [HttpPost("{tableId:guid}/redeal/answer")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Answer(Guid tableId, AnswerRequest request) =>
        MoveAsync(tableId, playerId => tables.Answer(tableId, playerId, request.Agreed));

    /// <summary>Rule 9.3.</summary>
    [HttpPost("{tableId:guid}/stay")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Stay(Guid tableId, StayRequest request) =>
        MoveAsync(tableId, playerId => tables.Stay(tableId, playerId, request.Another));

    /// <summary>Read, and ready for the next hand.</summary>
    [HttpPost("{tableId:guid}/read")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> ReadTheHand(Guid tableId) =>
        MoveAsync(tableId, playerId => tables.ReadTheHand(tableId, playerId));

    /// <summary>Rule 11.7.</summary>
    [HttpPost("{tableId:guid}/hands")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> ReadTheHands(Guid tableId) =>
        MoveAsync(tableId, playerId => tables.ReadTheHands(tableId, playerId));

    /// <summary>Rule 9.6.</summary>
    [HttpPost("{tableId:guid}/chair")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> GiveUpTheChair(Guid tableId) =>
        MoveAsync(tableId, playerId => tables.GiveUpTheChair(tableId, playerId));

    /// <summary>Rule 12.4.</summary>
    [HttpPost("{tableId:guid}/redeal/read")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> ReadTheResult(Guid tableId) =>
        MoveAsync(tableId, playerId => tables.ReadTheResult(tableId, playerId));

    /// <summary>Rule 3.5.</summary>
    [HttpPost("{tableId:guid}/restock")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> SeeTheRestock(Guid tableId) =>
        MoveAsync(tableId, playerId => tables.SeeTheRestock(tableId, playerId));

    /// <summary>Rule 12.6.</summary>
    [HttpPost("{tableId:guid}/redeal/keep")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Keep(Guid tableId, MeldRequest request) =>
        MoveAsync(tableId, playerId => tables.Keep(tableId, playerId, request.CardIds));

    /// <summary>The last thing this turn did, taken back.</summary>
    [HttpPost("{tableId:guid}/undo")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Undo(Guid tableId) =>
        MoveAsync(tableId, playerId => tables.Undo(tableId, playerId));

    /// <summary>
    /// A card onto a meld already lying on the table, which like laying one
    /// down happens inside a turn and ends neither half of it.
    /// </summary>
    [HttpPost("{tableId:guid}/add")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> AddToMeld(Guid tableId, AddRequest request) =>
        MoveAsync(tableId, playerId => tables.AddToMeld(tableId, playerId, request));

    /// <summary>
    /// A joker bought out of a meld with the card it was standing in for,
    /// which like the rest of these happens inside a turn.
    /// </summary>
    [HttpPost("{tableId:guid}/swap")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> SwapForJoker(Guid tableId, SwapRequest request) =>
        MoveAsync(tableId, playerId => tables.SwapForJoker(tableId, playerId, request));

    /// <summary>The second half, which ends the turn and hands it on.</summary>
    [HttpPost("{tableId:guid}/discard")]
    [ProducesResponseType<HandView>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Discard(Guid tableId, DiscardRequest request) =>
        MoveAsync(tableId, playerId => tables.Discard(tableId, playerId, request.CardId));

    /// <summary>
    /// Every move at a table is the same errand: find out who is asking, put
    /// it to the table, and tell the table what came of it. Only the middle
    /// of those three differs between them.
    /// </summary>
    private async Task<IActionResult> MoveAsync(Guid tableId, Func<Guid, Result<HandView>> move)
    {
        if (await accounts.GetCurrentPlayerAsync() is not { } player)
        {
            return Unauthorized();
        }

        var result = move(player.PlayerId);

        if (!result.IsSuccess)
        {
            return this.Failure(result);
        }

        await TellTheTableAsync(tableId);

        return Ok(result.Value);
    }

    private Task AnnounceAsync() =>
        lobby.Clients.All.SendAsync(LobbyEvents.TablesChanged, tables.All());

    private Task TellTheTableAsync(Guid tableId) => news.AboutTheHandAsync(tableId);
}
