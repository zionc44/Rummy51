import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-icon-close',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './icon-close.html',
  styleUrl: './icon-close.scss',
})
export class IconClose {}
