using Microsoft.Extensions.Options;
using Rummy51.Application.Authentication;
using Rummy51.Application.Common;
using Rummy51.Application.Games;
using Rummy51.Application.Tables;
using Rummy51.Domain.Entities;
using Rummy51.Domain.Game;

namespace Rummy51.Infrastructure.Tables;

/// <summary>
/// Memory only, for the same reason the lobby roster is: a table that has not
/// dealt a card holds nothing worth restoring. A series carrying scores across
/// several hands will be a different question, and this is where it gets asked.
/// </summary>
public sealed partial class InMemoryTables(
    IOptions<TestingSettings> testing,
    IOptions<TurnSettings> turns,
    TimeProvider clock) : ITables
{
    private readonly TestingSettings testing = testing.Value;

    // Two views of the same fact under one lock. The second answers the rule
    // that runs through everything here - a player sits at one table - without
    // walking every table to find out.
    private readonly Lock gate = new();
    private readonly Dictionary<Guid, OpenTable> tables = [];

    public IReadOnlyList<LobbyTable> All()
    {
        lock (gate)
        {
            // By id, which for version 7 is the order they were opened in.
            return [.. tables.Values.OrderBy(table => table.Id).Select(table => table.Describe())];
        }
    }

    public HandView? Hand(Guid tableId)
    {
        lock (gate)
        {
            return tables.TryGetValue(tableId, out var table) ? table.DescribeHand() : null;
        }
    }

    public Result<HandView> CutDeck(Guid tableId, Guid playerId, int position)
    {
        lock (gate)
        {
            if (!tables.TryGetValue(tableId, out var table))
            {
                return Result<HandView>.Fail(FailureKind.Validation, new Error("TableNotFound"));
            }

            if (table.CutterSeat is not { } cutter)
            {
                return Result<HandView>.Fail(FailureKind.Validation, new Error("HandNotStarted"));
            }

            if (table.SeatOf(playerId) != cutter)
            {
                return Result<HandView>.Fail(FailureKind.Validation, new Error("NotYoursToCut"));
            }

            if (!table.CutAt(position))
            {
                return Result<HandView>.Fail(FailureKind.Conflict, new Error("AlreadyCut"));
            }

            return Result<HandView>.Success(table.DescribeHand()!);
        }
    }

    public Result<HandView> Draw(Guid tableId, Guid playerId, DrawnFrom from) =>
        Move(tableId, playerId, (table, seat) => table.Draw(seat, from), Refused("CannotDraw"));

    public Result<HandView> Discard(Guid tableId, Guid playerId, int cardId) =>
        Move(
            tableId,
            playerId,
            (table, seat) => table.Discard(seat, cardId),
            WhyNotThrow);

    /// <summary>
    /// Why a throw was refused. Two of the rules of going down can catch a
    /// player out here, and the wrong one named is worse than none: what
    /// they laid is short, or what they took off the table is still in
    /// their hand. Anything else is a race or a bug, which is the usual
    /// case and has nothing to say.
    /// </summary>
    private static string WhyNotThrow(OpenTable table, int seat)
    {
        if (!table.HasPutBackWhatItTook(seat))
        {
            return "TakenCardStillHeld";
        }

        if (table.MustStillGoOut(seat))
        {
            return "FinishingCardMustWin";
        }

        return table.CouldEndTheTurn(seat) ? "CannotDiscard" : "GoingDownIsShort";
    }

    public Result<HandView> LayDown(Guid tableId, Guid playerId, IReadOnlyList<int> cardIds) =>
        Move(
            tableId,
            playerId,
            (table, seat) => table.LayDown(seat, cardIds),
            (table, seat) => WhyNotLay(table, seat, cardIds.Count));

    /// <summary>
    /// Why cards would not go down. One of the reasons is the player's to do
    /// something about and the screen cannot see it coming: rules 6.2 and 6.5
    /// keep cards back in the hand, and nothing the client knows says how
    /// many. The rest are races.
    /// </summary>
    private static string WhyNotLay(OpenTable table, int seat, int many)
    {
        if (table.CouldPartWith(seat, many))
        {
            return "CannotLayDown";
        }

        return table.GoingOutIsOpen ? "KeepACardToThrow" : "KeepTwoInTheFirstRound";
    }

    public Result<HandView> Undo(Guid tableId, Guid playerId) =>
        Move(tableId, playerId, (table, seat) => table.Undo(seat), Refused("NothingToUndo"));

    public Result<HandView> OfferARedeal(Guid tableId, Guid playerId) =>
        Move(
            tableId,
            playerId,
            (table, seat) => table.OfferARedeal(seat),
            Refused("CannotOfferARedeal"));

    public Result<HandView> ForceARedeal(Guid tableId, Guid playerId, bool atOnce) =>
        Move(
            tableId,
            playerId,
            (table, seat) => table.ForceARedeal(seat, atOnce),
            Refused("CannotForceARedeal"));

    public Result<HandView> Answer(Guid tableId, Guid playerId, bool agreed) =>
        Move(tableId, playerId, (table, seat) => table.Answer(seat, agreed), Refused("CannotAnswer"));

    public Result<HandView> ReadTheResult(Guid tableId, Guid playerId) =>
        Move(tableId, playerId, (table, seat) => table.ReadTheResult(seat), Refused("CannotAnswer"));

    public Result<HandView> Stay(Guid tableId, Guid playerId, bool another) =>
        Move(tableId, playerId, (table, seat) => table.Stay(seat, another), Refused("CannotStay"));

    public Result<HandView> ReadTheHand(Guid tableId, Guid playerId) =>
        Move(tableId, playerId, (table, seat) => table.ReadTheHand(seat), Refused("CannotRead"));

    public Result<HandView> ReadTheHands(Guid tableId, Guid playerId) =>
        Move(tableId, playerId, (table, seat) => table.ReadTheHands(seat), Refused("CannotReadTheHands"));

    public Result<HandView> GiveUpTheChair(Guid tableId, Guid playerId) =>
        Move(
            tableId,
            playerId,
            (table, seat) => table.GiveUpTheChair(seat),
            Refused("CannotGiveUpTheChair"));

    public Result<HandView> Keep(Guid tableId, Guid playerId, IReadOnlyList<int> cardIds) =>
        Move(tableId, playerId, (table, seat) => table.Keep(seat, cardIds), Refused("CannotKeep"));

    public Result<HandView> SeeTheRestock(Guid tableId, Guid playerId) =>
        Move(
            tableId,
            playerId,
            (table, seat) => table.SeeTheRestock(seat),
            Refused("CannotSeeTheRestock"));

    public RedealView RedealAsSeenBy(Guid tableId, Guid playerId)
    {
        lock (gate)
        {
            return tables.TryGetValue(tableId, out var table)
                ? table.RedealAsSeenBy(playerId)
                : new RedealView([], []);
        }
    }

    /// <summary>
    /// A player's move, which always asks the same three questions before the
    /// move itself: is there a table, are they sitting at it, and did the hand
    /// allow what they asked for. The hand owns the rules; this owns who is
    /// asking. The refusal is one code per move rather than a reason, because
    /// a client only ever offers a move it believes is legal - one that comes
    /// back refused is a race or a bug, and neither has anything to tell the
    /// player.
    /// </summary>
    private Result<HandView> Move(
        Guid tableId,
        Guid playerId,
        Func<OpenTable, int, bool> move,
        Func<OpenTable, int, string> refusal)
    {
        lock (gate)
        {
            if (!tables.TryGetValue(tableId, out var table))
            {
                return Result<HandView>.Fail(FailureKind.Validation, new Error("TableNotFound"));
            }

            var seat = table.SeatOf(playerId);

            if (seat == -1)
            {
                return Result<HandView>.Fail(FailureKind.Validation, new Error("NotAtThisTable"));
            }

            if (!move(table, seat))
            {
                return Result<HandView>.Fail(FailureKind.Conflict, new Error(refusal(table, seat)));
            }

            return Result<HandView>.Success(table.DescribeHand()!);
        }
    }

    public Result<HandView> AddToMeld(Guid tableId, Guid playerId, AddRequest join) =>
        Move(
            tableId,
            playerId,
            (table, seat) => table.AddTo(seat, join.Meld, join.CardId, join.End),
            Refused("CannotAddToMeld"));

    public Result<HandView> SwapForJoker(Guid tableId, Guid playerId, SwapRequest swap) =>
        Move(
            tableId,
            playerId,
            (table, seat) => table.SwapForJoker(seat, swap.Meld, swap.At, swap.CardId),
            Refused("CannotBuyThatJoker"));

    public IReadOnlyList<HeldCardView> CardsOf(Guid tableId, Guid playerId)
    {
        lock (gate)
        {
            return tables.TryGetValue(tableId, out var table) ? table.CardsOf(playerId) : [];
        }
    }

    public IReadOnlyList<GameRecord> TakeRecords()
    {
        lock (gate)
        {
            // Under the lock because the tables are, and out of it in the
            // same breath: what is taken here is written down by somebody
            // who is not holding anything up.
            return [.. tables.Values.SelectMany(table => table.TakeRecords())];
        }
    }

    public Swept ActForTheOverdue()
    {
        lock (gate)
        {
            // Under the same lock as every other move, because the clock is
            // one more thing that changes a table and must not meet a move
            // halfway through.
            var acted = new List<Guid>();
            var listChanged = false;

            foreach (var table in tables.Values.ToList())
            {
                if (table.ActForWhoeverRanOut())
                {
                    acted.Add(table.Id);
                }

                foreach (var playerId in table.LetGo())
                {
                    Stood(playerId, table.Id);
                }

                // Rules 9.3 and 10.8: a chair given up, or a game that is
                // over, changes what this table looks like to everybody who
                // is not at it.
                if (table.TakeRowChange())
                {
                    listChanged = true;

                    if (!acted.Contains(table.Id))
                    {
                        acted.Add(table.Id);
                    }
                }

                // Rule 10.4 can have emptied the last seat, which leaves a
                // table nobody is at.
                if (table.Deserted)
                {
                    Forget(table);
                    listChanged = true;
                }
            }

            return new Swept(acted, listChanged);
        }
    }

    public LobbyTable? Find(Guid tableId)
    {
        lock (gate)
        {
            return tables.TryGetValue(tableId, out var table) ? table.Describe() : null;
        }
    }

    /// <summary>A move with only one thing to say when it is refused.</summary>
    private static Func<OpenTable, int, string> Refused(string code) => (_, _) => code;

    private static Result<LobbyTable> Refused(string code, FailureKind kind) =>
        Result<LobbyTable>.Fail(kind, new Error(code));

}
