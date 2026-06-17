import { ChangeDetectionStrategy, Component, computed, inject, input, OnInit, output } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { PassengerDetails } from '../../core/domain/models/booking.models';
import { TravelDocumentType } from '../../core/domain/models/flight.models';

const DOCUMENT_RULES: Record<TravelDocumentType, { label: string; pattern: RegExp; hint: string }> = {
  Passport: { label: 'Passport Number', pattern: /^[A-Za-z0-9]{6,9}$/, hint: '6–9 letters/numbers' },
  NationalId: { label: 'National ID', pattern: /^[A-Za-z0-9]{5,12}$/, hint: '5–12 letters/numbers' },
};

@Component({
  selector: 'sky-passenger-form',
  imports: [ReactiveFormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <form [formGroup]="form" (ngSubmit)="submit()">
      <div formArrayName="passengers" class="passengers">
        @for (group of passengers.controls; track $index) {
          <fieldset class="card pax" [formGroupName]="$index">
            <legend><span class="pax__num tnum">{{ $index + 1 }}</span> Passenger</legend>

            <label>
              <span>Full name <span class="req">*</span></span>
              <input class="control" type="text" formControlName="fullName" autocomplete="name" />
              @if (showError($index, 'fullName')) {
                <span class="field-error">Full name is required.</span>
              }
            </label>

            <label>
              <span>Email <span class="req">*</span></span>
              <input class="control" type="email" formControlName="email" autocomplete="email" />
              @if (showError($index, 'email')) {
                <span class="field-error">Enter a valid email address.</span>
              }
            </label>

            <label class="doc">
              <span>{{ documentRule().label }} <span class="req">*</span></span>
              <input class="control" type="text" formControlName="documentNumber" [attr.aria-describedby]="'doc-hint-' + $index" />
              <small [id]="'doc-hint-' + $index" class="hint">{{ documentRule().hint }}</small>
              @if (showError($index, 'documentNumber')) {
                <span class="field-error">{{ documentRule().label }} must be {{ documentRule().hint }}.</span>
              }
            </label>
          </fieldset>
        }
      </div>

      <button class="btn btn-primary confirm" type="submit" [disabled]="submitting()">
        {{ submitting() ? 'Confirming…' : 'Confirm booking' }}
      </button>
    </form>
  `,
  styleUrl: './passenger-form.scss',
})
export class PassengerForm implements OnInit {
  private readonly fb = inject(FormBuilder);

  readonly passengerCount = input.required<number>();
  readonly requiredDocument = input.required<TravelDocumentType>();
  readonly submitting = input(false);
  readonly confirm = output<PassengerDetails[]>();

  protected readonly documentRule = computed(() => DOCUMENT_RULES[this.requiredDocument()]);

  readonly form = this.fb.group({
    passengers: this.fb.array<FormGroup>([]),
  });

  get passengers(): FormArray<FormGroup> {
    return this.form.get('passengers') as FormArray<FormGroup>;
  }

  ngOnInit(): void {
    const rule = DOCUMENT_RULES[this.requiredDocument()];
    for (let i = 0; i < this.passengerCount(); i++) {
      this.passengers.push(
        this.fb.group({
          fullName: ['', [Validators.required, Validators.maxLength(120)]],
          email: ['', [Validators.required, Validators.email]],
          documentNumber: ['', [Validators.required, Validators.pattern(rule.pattern)]],
        }),
      );
    }
  }

  protected showError(index: number, control: string): boolean {
    const ctrl = this.passengers.at(index).get(control);
    return !!ctrl && ctrl.invalid && (ctrl.touched || ctrl.dirty);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.confirm.emit(this.passengers.getRawValue() as PassengerDetails[]);
  }
}
