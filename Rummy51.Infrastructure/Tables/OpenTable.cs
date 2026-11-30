using Rummy51.Application.Authentication;
using Rummy51.Application.Tables;
using Rummy51.Domain.Entities;
using Rummy51.Domain.Game;

namespace Rummy51.Infrastructure.Tables;

/// <summary>
/// A table while it exists, which is only ever in memory. Seats are an array
/// rather than a list because their positions are the point: the one who
/// opened the table holds the first, and leaving empties a seat instead of
/// moving everyone along.
///
/// A turn is given one clock and everything done inside it runs on that one
/// clock - drawing, laying, taking back, buying. Only a throw restarts it,
/// because only a throw hands the turn on. The moves below say nothing about
/// the clock for that reason; where one does, it is the exception.
/// </summary>
internal sealed partial class OpenTable
{

    private readonly TestingSettings testing;
    private readonly TurnSettings turns;
    private readonly TimeProvider clock;
    private readonly Countdown countdown;
    private Hand? hand;
    private bool dealtOnce;

    public OpenTable(
        CreateTableRequest request,
        TestingSettings testing,
        TurnSettings turns,
        TimeProvider clock)
    {
        this.testing = testing;
        this.turns = turns;
        this.clock = clock;
        countdown = new Countdown(clock);

        // Version 7 is time-ordered, so listing tables by id lists them in the
        // order they were opened.
        Id = Guid.CreateVersion7();
        Mode = request.Mode;
        Limit = request.Limit;
        Jokers = request.Jokers;
        seats = new PlayerSummary?[request.Seats];
        gone = new DateTimeOffset?[request.Seats];
        here = new bool[request.Seats];
        totals = new int[request.Seats];
        handsPlayed = new int[request.Seats];
        outAfterHand = new int[request.Seats];
        readIt = new bool[request.Seats];
        readTheHands = new bool[request.Seats];
    }

    public Guid Id { get; }
    public GameMode Mode { get; }
    public int? Limit { get; }
    public int Jokers { get; }

    /// <summary>Null until the table has filled and a hand has begun.</summary>
    public int? CutterSeat => hand?.CutterSeat;

    public bool AwaitingCut => hand?.Phase == HandPhase.Cutting;

    /// <summary>
    /// The cut, and the deal that follows it. Nobody decides anything in
    /// between: at a table the cards are already going out.
    /// </summary>
    public bool CutAt(int position)
    {
        if (hand is null)
        {
            return false;
        }

        // Every deal and not only the first, because a redeal that nobody
        // can then go out on tells nothing about rule 8.2's first condition.
        // It costs rule 12.7: what comes out is a whole hand rather than
        // twelve and eleven on top of three kept, and the three everybody
        // chose are thrown back. That is a cheat, and so is the rest of it.
        if (testing.ArrangedHand)
        {
            hand = ArrangedDeal.For(hand, seats.Length, Jokers, position);
        }
        else if (testing.FourPairs && !dealtOnce)
        {
            hand = TestingDeals.ShuffledUntilFourPairs(hand, seats.Length, Jokers, position);
        }

        dealtOnce = true;

        if (!hand.CutAt(position))
        {
            return false;
        }

        hand.Deal();

        // Rule 7.1 takes it off the deck, and then nothing can say what it
        // was. It is the hand's own and belongs in what the hand is written
        // down as, so it is read while it is still there to read.
        dealtFinishingCard = hand.Deck.FinishingCard?.Code;

        // Not a wait for anybody: the cards are going out, and the screen
        // takes a few seconds over what the server did at once.
        Wait(turns.DealSeconds);

        return true;
    }

    /// <summary>Rules 3.2, 7.1.</summary>
    public bool Draw(int seat, DrawnFrom from) => hand?.Draw(seat, from) == true;

    /// <summary>Rules 4.1, 5.6.</summary>
    public bool LayDown(int seat, IReadOnlyList<int> cardIds) =>
        hand?.LayDown(seat, cardIds) == true;

    /// <summary>Rules 3.6, 7.4.</summary>
    public bool Undo(int seat) => hand?.Undo(seat) == true;

    /// <summary>Rule 5.6, which is one of the reasons a throw is refused.</summary>
    public bool CouldEndTheTurn(int seat) => hand?.CanEndTheTurn(seat) != false;

    public bool HasPutBackWhatItTook(int seat) => hand?.HasPutBackWhatItTook(seat) != false;

    public bool MustStillGoOut(int seat) => hand?.MustStillGoOut(seat) == true;

    public bool CouldPartWith(int seat, int many) => hand?.CanPartWith(seat, many) != false;

    public bool GoingOutIsOpen => hand?.CanFinish != false;

    /// <summary>Rules 5.7, 5.9, 5.10.</summary>
    public bool AddTo(int seat, int meldAt, int cardId, MeldEnd end) =>
        hand?.AddTo(seat, meldAt, cardId, end) == true;

    /// <summary>Rules 5.11, 5.12.</summary>
    public bool SwapForJoker(int seat, int meldAt, int at, int cardId) =>
        hand?.SwapForJoker(seat, meldAt, at, cardId) == true;

    /// <summary>Rules 12.1, 12.2.</summary>
    public bool CanOfferARedeal(int seat) => hand?.CanOfferARedeal(seat) == true;

    /// <summary>Rule 12.1. The turn's clock gives way to the offer's.</summary>
    public bool OfferARedeal(int seat) =>
        Moved(() => hand?.OfferARedeal(seat, clock.GetUtcNow()) == true);

    /// <summary>Rules 12.9 and 12.10, which do not wait for a turn.</summary>
    public bool ForceARedeal(int seat, bool atOnce) =>
        Moved(() => hand?.ForceARedeal(seat, atOnce, clock.GetUtcNow()) == true);

    /// <summary>Rule 12.3.</summary>
    public bool Answer(int seat, bool agreed) => Moved(() => hand?.Answer(seat, agreed) == true);

    /// <summary>Rule 12.4.</summary>
    public bool ReadTheResult(int seat) =>
        Moved(() => hand?.Read(seat, clock.GetUtcNow()) == true);

    /// <summary>Rule 12.6.</summary>
    public bool Keep(int seat, IReadOnlyList<int> cardIds) =>
        Moved(() => hand?.Keep(seat, cardIds) == true);

    /// <summary>Rule 3.5, seen.</summary>
    public bool SeeTheRestock(int seat) => Moved(() => hand?.SeeTheRestock(seat) == true);

    /// <summary>
    /// A move of a redeal, which is the one kind that moves the hand from
    /// one stage to another - so unlike the moves inside a turn, each one
    /// hands the clock to whatever the hand has become.
    /// </summary>
    private bool Moved(Func<bool> move)
    {
        var was = hand?.Phase;

        if (!move())
        {
            return false;
        }

        // Only where the stage itself changed. An answer among three is a
        // move inside the asking, and a table that began its twenty seconds
        // again at every one of them would never run out of them.
        if (hand?.Phase != was)
        {
            WaitForTheHand();
        }

        return true;
    }

    /// <summary>
    /// The one place a wait is set, so that the shortening below cannot be
    /// forgotten at one of the six moves that start one.
    /// </summary>
    private void Wait(int seconds) =>
        countdown.Restart(TimeSpan.FromSeconds(Watched ? seconds : Math.Min(seconds, turns.AwaySeconds)));

    /// <summary>
    /// Whether somebody is actually looking at the seat being waited for.
    /// A wait on nobody in particular - a vote, the keeping - is everybody's
    /// and is not cut short because one of them dropped.
    /// </summary>
    private bool Watched =>
        hand?.WaitingSeat is not { } seat || seat == -1 || gone[seat] is null;

    private void WaitForTheHand() =>
        Wait(hand?.Phase switch
        {
            HandPhase.Cutting => turns.CutSeconds,
            HandPhase.Dealing => turns.DealSeconds,
            HandPhase.Offering => turns.OfferSeconds,
            HandPhase.Answered => turns.ResultSeconds,
            HandPhase.Keeping => turns.KeepSeconds,
            HandPhase.Restocking => turns.RestockSeconds,
            _ => turns.TurnSeconds,
        });

    /// <summary>
    /// Only the wait this seat was holding up. Any other and a second device
    /// dropping would hand the player in turn a fresh clock.
    /// </summary>
    private void WaitAgainFor(int seat)
    {
        if (hand?.WaitingSeat == seat)
        {
            WaitForTheHand();
        }
    }

    /// <summary>Rule 3.2, which hands the turn on and the clock with it.</summary>
    public bool Discard(int seat, int cardId)
    {
        if (hand?.Discard(seat, cardId) != true)
        {
            return false;
        }

        WaitForTheHand();
        TheHandEnded();

        return true;
    }

    /// <summary>Rule 3.6, so one player who walked away cannot hold the rest.</summary>
    public bool ActForWhoeverRanOut()
    {
        if (hand is null || !countdown.HasRunOut)
        {
            return false;
        }

        // Rule 11.7 before anything else, the hand being over and nothing
        // else being waited for while it is read.
        if (ShowTheNextThing())
        {
            return true;
        }

        // Read before anything below moves the hand on, because what the
        // table was waiting for is the whole of what this says.
        // Rules 9.3 and 10.8: the game is over and the table is asking,
        // so what ran out is the question and not anybody's turn. Nobody
        // stopped watching a seat; there is no seat being waited on.
        if (NobodyElseIsStaying())
        {
            return true;
        }

        // The result has stood long enough to be read, so rule 9.4 gets on
        // with it. Nobody stopped watching anything; there is no seat the
        // table was waiting on.
        if (DealTheNextHand())
        {
            return true;
        }

        StoppedWatching(hand.WaitingSeat);

        if (hand.Phase == HandPhase.Cutting)
        {
            // There is no wrong place to cut, so it is cut where chance says.
            return CutAt(Random.Shared.Next(hand.Deck.Size));
        }

        if (hand.Phase == HandPhase.Dealing)
        {
            return BeginPlay();
        }

        if (hand.Phase is HandPhase.Offering or HandPhase.Answered
            or HandPhase.Keeping or HandPhase.Restocking)
        {
            return Moved(() => hand.Phase switch
            {
                HandPhase.Offering => hand.TakeSilenceAsAgreement(),
                HandPhase.Answered => hand.StopShowingTheResult(clock.GetUtcNow()),
                HandPhase.Restocking => hand.RestockForWhoeverHasNot(),
                _ => hand.KeepForWhoeverHasNot(),
            });
        }

        PlayTheTurnFor(hand.TurnSeat);

        // However that went, the table is no longer waiting for the move it
        // was waiting for. A wait left standing is asked again every tick,
        // for ever. This way round, because counting the hand sets the
        // longer wait of the two and that one is the answer.
        WaitForTheHand();
        TheHandEnded();

        return true;
    }

    private bool BeginPlay()
    {
        if (hand?.Begin() != true)
        {
            return false;
        }

        Wait(turns.FirstTurnSeconds);

        return true;
    }

    /// <summary>Rule 3.6. What it means for the cards is the hand's to say.</summary>
    private bool PlayTheTurnFor(int seat) => hand?.PlayOutTheTurn(seat) == true;

}
