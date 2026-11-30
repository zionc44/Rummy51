using Rummy51.Application.Tables;
using Rummy51.Domain.Game;

namespace Rummy51.Infrastructure.Tables;

/// <summary>
/// Rule 11.7: what a table is shown of a hand that has ended, before it is
/// asked anything. The board as the last turn left it, and then the hands
/// everybody was still holding.
///
/// The stages are the table's and not each screen's, which is the whole of
/// why they are here. A screen that held its own clock would have the
/// table's running underneath it, and rule 10.8 reads a clock run out as a
/// seat given up: whoever read the hands would pay for reading them.
/// </summary>
internal sealed partial class OpenTable
{
    /// <summary>Rule 11.7: who has read the hands, which is what shortens it.</summary>
    private readonly bool[] readTheHands;

    private Shown shown;

    public Shown Shown => shown;

    /// <summary>
    /// What the table is holding, once it may be looked at. Rule 11.1 is
    /// the rest of the time, so this is empty at every other moment and the
    /// cards are nowhere near a client.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<string>> HeldAtTheEnd =>
        shown == Shown.Hands && hand is not null
            ? [.. hand.Hands.Select(IReadOnlyList<string> (cards) =>
                [.. cards.Select(held => held.Card.Code)])]
            : [];

    private void ShowTheHand()
    {
        shown = Shown.Board;
        Array.Clear(readTheHands);
        Wait(turns.BoardShownSeconds);
    }

    /// <summary>
    /// One stage done. Called where every other wait running out is, so the
    /// showing is paced by the same clock as the cut and the turn.
    /// </summary>
    private bool ShowTheNextThing()
    {
        switch (shown)
        {
            case Shown.Board:
                shown = Shown.Hands;
                Wait(turns.HandsShownSeconds);

                return true;

            case Shown.Hands:
                TheShowingEnded();

                return true;

            default:
                return false;
        }
    }

    /// <summary>Read, and done with the hands.</summary>
    public bool ReadTheHands(int seat)
    {
        if (shown != Shown.Hands || seat < 0 || seat >= seats.Length || seats[seat] is null)
        {
            return false;
        }

        readTheHands[seat] = true;

        // Whoever is not watching cannot press anything, and the clock is
        // what covers them.
        if (Enumerable.Range(0, seats.Length).All(one => !Watching(one) || readTheHands[one]))
        {
            TheShowingEnded();
        }

        return true;
    }

    /// <summary>Over, so rule 9.4 or rule 9.3 gets on with it.</summary>
    private void TheShowingEnded()
    {
        shown = Shown.Nothing;

        if (!TheGameIsOver)
        {
            showing = true;
            Wait(turns.BetweenHandsSeconds);

            return;
        }

        AskWhoIsStaying();
    }
}
