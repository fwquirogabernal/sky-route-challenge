import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { MAX_COMPARE } from '../../core/application/compare.store';

/** Sticky bar that appears once the user marks flights to compare. */
@Component({
  selector: 'sky-compare-bar',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="bar" role="region" aria-label="Compare flights">
      <span class="bar__count">
        <strong class="tnum">{{ count() }}</strong> of {{ max }} selected to compare
      </span>
      <div class="bar__actions">
        <button class="btn btn-ghost" type="button" (click)="clear.emit()">Clear</button>
        <button class="btn btn-primary" type="button" [disabled]="!canCompare()" (click)="compare.emit()">
          Compare
        </button>
      </div>
    </div>
  `,
  styleUrl: './compare-bar.scss',
})
export class CompareBar {
  readonly count = input.required<number>();
  readonly canCompare = input.required<boolean>();
  readonly compare = output<void>();
  readonly clear = output<void>();

  protected readonly max = MAX_COMPARE;
}
