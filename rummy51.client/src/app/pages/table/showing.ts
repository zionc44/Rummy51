import { Signal, computed, linkedSignal } from '@angular/core';
import { HandView, Shown, TableSeat } from '../../core/lobby/lobby.models';
import { RevealRow } from './hand-reveal/hand-reveal';
import { Moves } from './moves';

/**
 * Rule 11.7 as this player sees it: the board, and then the hands.
 *
 * Which stage the table is at is the table's answer and not this one's -
 * a screen keeping its own clock would have the table's running underneath
 * it, and rule 10.8 reads a clock run out as a seat given up. All that is
 * kept here is whether this player has pressed the button, because that
 * closes their window and nobody else's.
 */
export class Showing {
  constructor(
    private readonly hand: Signal<HandView | null>,
    private readonly seats: Signal<readonly TableSeat[]>,
    private readonly ownSeat: Signal<number>,
    private readonly moves: Moves,
  ) {}

  /** The table as the last turn left it, with nothing laid over it. */
  readonly board = computed(() => this.stage() === 'board');

  /** What everybody was holding, until this player has done with it. */
  readonly hands = computed(() => this.stage() === 'hands' && !this.read());

  /** Whether rule 11.7 is still in front of this player. */
  readonly covered = computed(() => this.board() || this.hands());

  /** A line a seat, in seating order, and only the seats the hand was dealt to. */
  readonly rows = computed((): readonly RevealRow[] => {
    const hand = this.hand();

    if (hand === null) {
      return [];
    }

    return hand.heldAtTheEnd
      .map((cards, seat) => ({ seat, cards }))
      .filter(({ seat }) => hand.playing[seat] === true)
      .map(({ seat, cards }) => ({
        cards,
        name: this.seats()[seat]?.displayName ?? '',
        mine: seat === this.ownSeat(),
        won: seat === hand.winnerSeat,
      }));
  });

  /** Read, and done with. The table goes on when everybody watching has. */
  readTheHands(): void {
    this.read.set(true);
    this.moves.readTheHands();
  }

  private readonly stage = computed((): Shown => this.hand()?.shown ?? 'nothing');

  /**
   * Put back by the stage changing rather than by the next hand, so that a
   * button pressed at the end of one hand does not close the window at the
   * end of the next.
   */
  private readonly read = linkedSignal<Shown, boolean>({
    source: this.stage,
    computation: () => false,
  });
}
