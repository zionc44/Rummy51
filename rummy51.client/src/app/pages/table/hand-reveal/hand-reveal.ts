import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { pictureOf } from '../../../core/cards/deck';

/** One player as the hand left them, and the cards it left them holding. */
export interface RevealRow {
  readonly name: string;
  readonly cards: readonly string[];
  readonly mine: boolean;
  readonly won: boolean;
}

/**
 * Rule 11.7: what everybody was still holding when the hand ended, which
 * until that moment rule 11.1 kept. It is the only screen in the game that
 * shows somebody else's cards, and it is shown after there is nothing left
 * to do with them.
 */
@Component({
  selector: 'app-hand-reveal',
  imports: [TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './hand-reveal.html',
  styleUrl: './hand-reveal.scss',
})
export class HandReveal {
  readonly rows = input<readonly RevealRow[]>([]);

  readonly left = input(0);

  readonly closed = output<void>();

  protected readonly picture = pictureOf;
}
