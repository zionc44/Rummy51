import { ChangeDetectionStrategy, Component, ElementRef, viewChild } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { IconClose } from '../icons/icon-close/icon-close';

/**
 * The rules as a player reads them, short, over whatever page they were
 * asked for on. Over it and not instead of it, and never in a tab of its
 * own: a second tab is a second connection, which the account allows one
 * of, and at a table the one it took over is the one playing the hand.
 *
 * docs/rules.md is where the rules are stated and this is a second telling
 * of them, so a rule changed there is a rule to look for here.
 */
@Component({
  selector: 'app-rules-dialog',
  imports: [TranslatePipe, IconClose],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './rules-dialog.html',
  styleUrl: './rules-dialog.scss',
  // A click on the backdrop is for the mouse only; the keyboard has Escape,
  // which a modal dialog answers by itself.
  host: { '(click)': 'closeOnBackdrop($event)' },
})
export class RulesDialog {
  private readonly dialog = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');

  protected readonly chapters = [
    'deck',
    'deal',
    'turn',
    'melds',
    'down',
    'finish',
    'finishingCard',
    'scoring',
    'redeal',
    'modes',
    'leaving',
  ];

  open(): void {
    this.dialog().nativeElement.showModal();
  }

  protected close(): void {
    this.dialog().nativeElement.close();
  }

  // The panel fills the dialog, so a click that lands on the dialog itself
  // landed on the backdrop around it.
  protected closeOnBackdrop(event: MouseEvent): void {
    if (event.target === this.dialog().nativeElement) {
      this.close();
    }
  }

  // Until the language has loaded, the pipe answers with the key itself,
  // and a string would be iterated a letter at a time.
  protected points(value: unknown): string[] {
    return Array.isArray(value) ? value : [];
  }
}
