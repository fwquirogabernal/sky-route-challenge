import { ChangeDetectionStrategy, Component, inject, input, output } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Airport, CABIN_CLASSES, CabinClass, SearchCriteria } from '../../core/domain/models/flight.models';

function distinctRoute(control: AbstractControl): ValidationErrors | null {
  const origin = control.get('origin')?.value;
  const destination = control.get('destination')?.value;
  return origin && destination && origin === destination ? { sameRoute: true } : null;
}

@Component({
  selector: 'sky-search-form',
  imports: [ReactiveFormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <form class="card search" [formGroup]="form" (ngSubmit)="submit()">
      <div class="route">
        <label class="route__field">
          <span class="eyebrow">From</span>
          <select class="control" formControlName="origin" aria-label="Origin airport">
            <option value="" disabled>Choose origin</option>
            @for (a of airports(); track a.code) {
              <option [value]="a.code">{{ a.city }} · {{ a.code }}</option>
            }
          </select>
        </label>

        <button
          type="button"
          class="swap"
          (click)="swap()"
          aria-label="Swap origin and destination"
          title="Swap"
        >
          ⇄
        </button>

        <label class="route__field">
          <span class="eyebrow">To</span>
          <select class="control" formControlName="destination" aria-label="Destination airport">
            <option value="" disabled>Choose destination</option>
            @for (a of airports(); track a.code) {
              <option [value]="a.code">{{ a.city }} · {{ a.code }}</option>
            }
          </select>
        </label>
      </div>

      <div class="options">
        <label class="opt">
          <span class="eyebrow">Departure</span>
          <input class="control" type="date" formControlName="departureDate" [min]="minDate" />
        </label>

        <div class="opt">
          <span class="eyebrow">Passengers</span>
          <div class="stepper" role="group" aria-label="Number of passengers">
            <button type="button" (click)="adjustPassengers(-1)" [disabled]="passengers <= 1" aria-label="Remove passenger">−</button>
            <span class="stepper__value tnum" aria-live="polite">{{ passengers }}</span>
            <button type="button" (click)="adjustPassengers(1)" [disabled]="passengers >= 9" aria-label="Add passenger">+</button>
          </div>
        </div>

        <div class="opt cabin">
          <span class="eyebrow">Cabin</span>
          <div class="segmented" role="group" aria-label="Cabin class">
            @for (c of cabins; track c) {
              <button
                type="button"
                class="segmented__btn"
                [class.is-active]="cabin === c"
                [attr.aria-pressed]="cabin === c"
                (click)="setCabin(c)"
              >
                {{ c }}
              </button>
            }
          </div>
        </div>

        <button class="btn btn-primary search__cta" type="submit" [disabled]="form.invalid || loading()">
          {{ loading() ? 'Searching…' : 'Search flights' }}
        </button>
      </div>

      @if (form.hasError('sameRoute')) {
        <p class="field-error">Origin and destination must be different.</p>
      }
    </form>
  `,
  styleUrl: './search-form.scss',
})
export class SearchForm {
  private readonly fb = inject(FormBuilder);

  readonly airports = input.required<readonly Airport[]>();
  readonly loading = input(false);
  readonly search = output<SearchCriteria>();

  readonly cabins = CABIN_CLASSES;
  protected readonly minDate = new Date().toISOString().slice(0, 10);

  readonly form = this.fb.nonNullable.group(
    {
      origin: ['', Validators.required],
      destination: ['', Validators.required],
      departureDate: [this.minDate, Validators.required],
      passengers: [1, [Validators.required, Validators.min(1), Validators.max(9)]],
      cabin: ['Economy' as CabinClass, Validators.required],
    },
    { validators: distinctRoute },
  );

  protected get passengers(): number {
    return this.form.controls.passengers.value;
  }

  protected get cabin(): CabinClass {
    return this.form.controls.cabin.value;
  }

  protected swap(): void {
    const { origin, destination } = this.form.controls;
    const o = origin.value;
    origin.setValue(destination.value);
    destination.setValue(o);
  }

  protected adjustPassengers(delta: number): void {
    const next = Math.min(9, Math.max(1, this.passengers + delta));
    this.form.controls.passengers.setValue(next);
  }

  protected setCabin(cabin: CabinClass): void {
    this.form.controls.cabin.setValue(cabin);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.search.emit(this.form.getRawValue());
  }
}
