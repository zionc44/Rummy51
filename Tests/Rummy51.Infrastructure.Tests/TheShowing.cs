namespace Rummy51.Infrastructure.Tests;

/// <summary>
/// Rule 11.7: a hand that is over is shown before the table is asked
/// anything. The stages are the table's own, which is what keeps rule
/// 10.8's clock from running while somebody is reading them.
/// </summary>
public class TheShowing
{
    [Fact]
    public void Rule_11_7_a_hand_that_ends_shows_the_board_first()
    {
        var table = Opened.Arranged().ShowTheHand();

        Assert.Equal(Shown.Board, table.Hand.Shown);
        Assert.Empty(table.Hand.HeldAtTheEnd);
    }

    [Fact]
    public void Rule_11_1_holds_until_the_hands_are_shown()
    {
        var table = Opened.Arranged().ShowTheHand();

        table.Tick(table.Turns.BoardShownSeconds);

        Assert.Equal(Shown.Hands, table.Hand.Shown);
        Assert.Equal(2, table.Hand.HeldAtTheEnd.Count);
    }

    [Fact]
    public void Rule_11_7_and_the_loser_is_shown_holding_what_they_held()
    {
        var table = Opened.Arranged().ShowTheHand();

        table.Tick(table.Turns.BoardShownSeconds);

        var winner = table.Hand.WinnerSeat;

        Assert.Empty(table.Hand.HeldAtTheEnd[winner]);
        Assert.NotEmpty(table.Hand.HeldAtTheEnd[(winner + 1) % 2]);
    }

    /// <summary>
    /// The whole of why the stages are the table's. Rule 10.8 reads a clock
    /// run out as a seat given up, so a question asked under the showing
    /// would take the seat of whoever was reading it.
    /// </summary>
    [Fact]
    public void Rule_11_7_asks_nothing_while_it_is_being_read()
    {
        var table = Opened.Arranged().ShowTheHand();

        Assert.Empty(table.Hand.Staying);

        table.Tick(table.Turns.BoardShownSeconds);

        Assert.Empty(table.Hand.Staying);
    }

    [Fact]
    public void Rule_9_3_is_asked_once_the_showing_has_run_out()
    {
        var table = Opened.Arranged().ShowTheHand();

        table.Tick(table.Turns.BoardShownSeconds);
        table.Tick(table.Turns.HandsShownSeconds);

        Assert.Equal(Shown.Nothing, table.Hand.Shown);
        Assert.Equal(2, table.Hand.Staying.Count);
    }

    [Fact]
    public void Rule_11_7_and_everybody_having_read_it_does_not_wait()
    {
        var table = Opened.Arranged().ShowTheHand();

        table.Tick(table.Turns.BoardShownSeconds);
        table.Tables.ReadTheHands(table.Id, table.Who(0));

        Assert.Equal(Shown.Hands, table.Hand.Shown);

        table.Tables.ReadTheHands(table.Id, table.Who(1));

        Assert.Equal(Shown.Nothing, table.Hand.Shown);
        Assert.Equal(2, table.Hand.Staying.Count);
    }

    [Fact]
    public void Rule_11_7_is_not_read_before_the_hands_are_shown()
    {
        var table = Opened.Arranged().ShowTheHand();

        Assert.False(table.Tables.ReadTheHands(table.Id, table.Who(0)).IsSuccess);
    }
}
