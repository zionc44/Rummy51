import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-icon-book',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './icon-book.html',
  styleUrl: './icon-book.scss',
})
export class IconBook {}
