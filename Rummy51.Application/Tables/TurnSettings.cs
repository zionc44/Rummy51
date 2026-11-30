namespace Rummy51.Application.Tables;

/// <summary>
/// How long the table waits before rule 3.6 acts for a player - its own
/// business, which is why this is configuration. Three numbers rather than
/// one with arithmetic, half of fifteen being seven and a half.
///
/// The clock is not there to hurry anybody. It is there so that one slow
/// player cannot hold three others still.
/// </summary>
public sealed class TurnSettings
{
    public const string SectionName = "Turns";

    /// <summary>One click on a deck nobody can read, so it needs less than a turn.</summary>
    public int CutSeconds { get; init; } = 8;

    /// <summary>Rule 12.4: how long the table has to answer before silence agrees.</summary>
    public int OfferSeconds { get; init; } = 20;

    /// <summary>Rule 10.8: how long a seat is held for an answer about another game.</summary>
    public int StaySeconds { get; init; } = 15;

    /// <summary>
    /// How long a hand's result stands before the next one is dealt. Rule
    /// 9.4 would deal at once; this is the table being read rather than the
    /// game being slow.
    /// </summary>
    public int BetweenHandsSeconds { get; init; } = 15;

    /// <summary>Rule 11.7: the board as the last turn left it, uncovered.</summary>
    public int BoardShownSeconds { get; init; } = 5;

    /// <summary>Rule 11.7: what everybody was holding, which takes reading.</summary>
    public int HandsShownSeconds { get; init; } = 15;

    /// <summary>
    /// Long enough to read who agreed and who refused, which rule 12.4 puts
    /// in front of everybody before anything moves.
    /// </summary>
    public int ResultSeconds { get; init; } = 10;

    /// <summary>Rule 12.6: how long three cards take to choose.</summary>
    public int KeepSeconds { get; init; } = 30;

    /// <summary>
    /// Rule 3.5: long enough to read that the pile has gone back into the
    /// deck. There is nothing to decide, so this is reading and no more.
    /// </summary>
    public int RestockSeconds { get; init; } = 10;

    /// <summary>
    /// The server dealt them the moment the deck was cut, but on the screen
    /// they are still going out, and the first player's time should not be
    /// spent watching that.
    /// </summary>
    public int DealSeconds { get; init; } = 5;

    /// <summary>
    /// The first player has a whole hand to take in, sort and decide about
    /// before they discard, which is more than any later turn asks.
    /// </summary>
    public int FirstTurnSeconds { get; init; } = 30;

    public int TurnSeconds { get; init; } = 15;

    /// <summary>
    /// What a wait is cut to when the seat it waits for is not being watched.
    /// Rule 3.6 is going to act for them either way, and three players should
    /// not spend a whole turn watching a chair nobody is in.
    /// </summary>
    public int AwaySeconds { get; init; } = 5;

}
