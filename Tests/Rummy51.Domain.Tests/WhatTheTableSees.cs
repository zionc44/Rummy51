namespace Rummy51.Domain.Tests;

/// <summary>
/// Chapter 11, and for now the part of it that moves: what a turn has put
/// on the table, which the table may read while it is happening and until
/// the next turn begins.
/// </summary>
public class WhatTheTableSees
{
    [Fact]
    public void Rule_11_4_what_a_turn_lays_is_marked()
    {
        var hand = Dealt.Holding(Dealt.AWinningHand);
        var seat = hand.TurnSeat;
        var cards = TheTurn.Held(hand, seat);

        Assert.True(hand.LayDown(seat, [.. cards[0..4]]));

        Assert.Equal(cards[0..4], hand.JustLaid);
    }

    [Fact]
    public void Rule_11_4_a_card_added_to_a_meld_is_marked_too()
    {
        var hand = Dealt.Holding(Dealt.AWinningHand);
        var seat = hand.TurnSeat;
        var cards = TheTurn.Held(hand, seat);

        // Rule 5.7 wants them down before they may add, so the showing goes
        // first and the eight of spades goes on the run afterwards.
        hand.LayDown(seat, [.. cards[0..4]]);
        hand.LayDown(seat, [.. cards[4..8]]);

        Assert.True(hand.AddTo(seat, 0, cards[11], MeldEnd.Back));

        Assert.Contains(cards[11], hand.JustLaid);
    }

    [Fact]
    public void Rule_11_4_a_mark_outlives_the_turn_that_made_it()
    {
        var (hand, cards) = AfterAShowing();

        Assert.Equal(cards[0..8], hand.JustLaid);
    }

    [Fact]
    public void Rule_11_4_and_goes_out_when_the_next_player_draws()
    {
        var (hand, _) = AfterAShowing();

        Assert.True(hand.Draw(hand.TurnSeat, DrawnFrom.Stock));

        Assert.Empty(hand.JustLaid);
    }

    [Fact]
    public void Rule_11_4_taking_a_meld_back_takes_its_mark()
    {
        var hand = Dealt.Holding(Dealt.AWinningHand);
        var seat = hand.TurnSeat;
        var cards = TheTurn.Held(hand, seat);

        hand.LayDown(seat, [.. cards[0..4]]);
        hand.Undo(seat);

        Assert.Empty(hand.JustLaid);
    }

    /// <summary>
    /// Two melds laid and the turn ended on them, which comes to the
    /// fifty-one rule 5.6 asks for and carries the clean run with it.
    /// </summary>
    private static (Hand Hand, int[] Cards) AfterAShowing()
    {
        var hand = Dealt.Holding(Dealt.AWinningHand);
        var seat = hand.TurnSeat;
        var cards = TheTurn.Held(hand, seat);

        hand.LayDown(seat, [.. cards[0..4]]);
        hand.LayDown(seat, [.. cards[4..8]]);
        hand.Discard(seat, cards[^1]);

        return (hand, cards);
    }
}
