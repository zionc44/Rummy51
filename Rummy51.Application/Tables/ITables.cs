using Rummy51.Application.Authentication;
using Rummy51.Application.Games;
using Rummy51.Application.Common;
using Rummy51.Domain.Game;

namespace Rummy51.Application.Tables;

/// <summary>
/// Every table that is open, and who is sitting at each. One rule runs through
/// all of it: a player occupies at most one seat, so opening a table and
/// joining one are the same move and neither is possible while already seated.
/// </summary>
public interface ITables
{
    Result<LobbyTable> Open(CreateTableRequest request, PlayerSummary player);

    Result<LobbyTable> Join(Guid tableId, PlayerSummary player);

    IReadOnlyList<LobbyTable> All();

    /// <summary>Null while it has not begun.</summary>
    HandView? Hand(Guid tableId);

    /// <summary>Rule 2.2.</summary>
    Result<HandView> CutDeck(Guid tableId, Guid playerId, int position);

    /// <summary>Rules 3.2, 7.1.</summary>
    Result<HandView> Draw(Guid tableId, Guid playerId, DrawnFrom from);

    /// <summary>Rule 3.2. The card is named by its number, the order being the player's own.</summary>
    Result<HandView> Discard(Guid tableId, Guid playerId, int cardId);

    /// <summary>Rules 4.1, 5.6.</summary>
    Result<HandView> LayDown(Guid tableId, Guid playerId, IReadOnlyList<int> cardIds);

    /// <summary>Rules 3.6, 7.4.</summary>
    Result<HandView> Undo(Guid tableId, Guid playerId);

    /// <summary>Rules 12.1, 12.2.</summary>
    Result<HandView> OfferARedeal(Guid tableId, Guid playerId);

    /// <summary>Rules 12.9 and 12.10.</summary>
    Result<HandView> ForceARedeal(Guid tableId, Guid playerId, bool atOnce);

    /// <summary>Rule 12.3.</summary>
    Result<HandView> Answer(Guid tableId, Guid playerId, bool agreed);

    /// <summary>Rule 12.4.</summary>
    Result<HandView> ReadTheResult(Guid tableId, Guid playerId);

    /// <summary>Rule 9.3.</summary>
    Result<HandView> Stay(Guid tableId, Guid playerId, bool another);

    /// <summary>Rule 9.6.</summary>
    Result<HandView> GiveUpTheChair(Guid tableId, Guid playerId);

    /// <summary>Read what the hand came to, and ready for the next.</summary>
    Result<HandView> ReadTheHand(Guid tableId, Guid playerId);

    /// <summary>Rule 11.7.</summary>
    Result<HandView> ReadTheHands(Guid tableId, Guid playerId);

    /// <summary>Rule 12.6.</summary>
    Result<HandView> Keep(Guid tableId, Guid playerId, IReadOnlyList<int> cardIds);

    /// <summary>Rule 3.5.</summary>
    Result<HandView> SeeTheRestock(Guid tableId, Guid playerId);

    /// <summary>Rules 5.7, 5.9, 5.10.</summary>
    Result<HandView> AddToMeld(Guid tableId, Guid playerId, AddRequest join);

    /// <summary>Rules 5.11, 5.12.</summary>
    Result<HandView> SwapForJoker(Guid tableId, Guid playerId, SwapRequest swap);

    /// <summary>
    /// Rule 11.1, which is why they are asked for separately rather than
    /// carried by <see cref="HandView"/>: they go to one connection and
    /// never to a group. Empty before the deal and for anybody not seated.
    /// </summary>
    IReadOnlyList<HeldCardView> CardsOf(Guid tableId, Guid playerId);

    /// <summary>
    /// Rule 12.4: the answers as this player may see them, which is nothing
    /// but the offerer's until they have answered themselves. Empty when
    /// there is no offer on the table.
    /// </summary>
    RedealView RedealAsSeenBy(Guid tableId, Guid playerId);

    /// <summary>
    /// Rule 3.6, and the tables that changed because of it. Called by the
    /// clock and by nobody else: the one move here that nobody asked for.
    /// </summary>
    /// <summary>Rule 10.1: not watching this table, however that came about.</summary>
    bool WentAway(Guid playerId, Guid tableId);

    bool WentAwayFromEverything(Guid playerId);

    /// <summary>Where they are, which is nowhere else.</summary>
    bool Watching(Guid playerId, Guid tableId);

    Swept ActForTheOverdue();

    /// <summary>
    /// Everything the tables have produced that outlives them, taken rather
    /// than read: whoever asks is taking responsibility for writing it down.
    /// </summary>
    IReadOnlyList<GameRecord> TakeRecords();

    LobbyTable? Find(Guid tableId);
}
