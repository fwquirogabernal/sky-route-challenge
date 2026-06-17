import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { BookingStore } from '../../core/application/booking.store';
import { SelectionStore } from '../../core/application/selection.store';
import { PassengerDetails } from '../../core/domain/models/booking.models';
import { DurationPipe } from '../../shared/pipes/duration.pipe';
import { PassengerForm } from './passenger-form';

@Component({
  selector: 'sky-booking-page',
  imports: [CurrencyPipe, DatePipe, DurationPipe, RouterLink, PassengerForm],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @let current = selection.selection();
    @if (current; as sel) {
      @let flight = sel.flight;

      @if (store.status() === 'success') {
        <section class="boarding-pass" role="status">
          <div class="bp__stub">
            <span class="eyebrow">Booking confirmed</span>
            <p class="bp__route">{{ flight.originCode }} → {{ flight.destinationCode }}</p>
            <p class="bp__ref-label eyebrow">Reference</p>
            <p class="bp__ref tnum">{{ store.confirmation()?.reference }}</p>
          </div>
          <div class="bp__body">
            <span class="check" aria-hidden="true">✓</span>
            <h1>You're all set</h1>
            <p>
              {{ store.confirmation()?.passengers }} passenger(s) ·
              <strong class="tnum">{{ store.confirmation()?.totalPrice?.amount | currency: flight.totalPrice.currency }}</strong>
              paid
            </p>
            <a routerLink="/" class="btn btn-primary" (click)="startOver()">Search more flights</a>
          </div>
        </section>
      } @else {
        <a routerLink="/" class="back">← Back to results</a>
        <h1 class="page-title">Review &amp; book</h1>

        <div class="grid">
          <div class="col-main">
            <section class="card summary">
              <header class="summary__head">
                <div>
                  <p class="eyebrow">{{ sel.isInternational ? 'International' : 'Domestic' }}</p>
                  <h2 class="summary__route">{{ flight.originCode }} <span class="arrow">→</span> {{ flight.destinationCode }}</h2>
                </div>
                <span class="airline-chip">{{ flight.provider }} · {{ flight.flightNumber }}</span>
              </header>
              <dl class="summary__grid">
                <div><dt class="eyebrow">Departs</dt><dd class="tnum">{{ flight.departureTime | date: 'medium' }}</dd></div>
                <div><dt class="eyebrow">Arrives</dt><dd class="tnum">{{ flight.arrivalTime | date: 'medium' }}</dd></div>
                <div><dt class="eyebrow">Duration</dt><dd class="tnum">{{ flight.durationMinutes | duration }}</dd></div>
                <div><dt class="eyebrow">Cabin</dt><dd>{{ flight.cabinClass }}</dd></div>
              </dl>
            </section>

            <section>
              <h2>Passenger details</h2>
              <sky-passenger-form
                [passengerCount]="flight.passengers"
                [requiredDocument]="sel.requiredDocument"
                [submitting]="store.status() === 'submitting'"
                (confirm)="onConfirm($event)"
              />
              @if (store.status() === 'error') {
                <p class="field-error" role="alert">{{ store.error() }}</p>
              }
            </section>
          </div>

          <aside class="col-side">
            <section class="card breakdown">
              <h2 class="breakdown__title">Price</h2>
              <div class="row">
                <span>{{ flight.pricePerPassenger.amount | currency: flight.pricePerPassenger.currency }} × {{ flight.passengers }}</span>
                <span class="tnum">{{ flight.totalPrice.amount | currency: flight.totalPrice.currency }}</span>
              </div>
              <div class="row total">
                <span>Total</span>
                <strong class="tnum">{{ flight.totalPrice.amount | currency: flight.totalPrice.currency }}</strong>
              </div>
              <p class="breakdown__note">Taxes &amp; provider fees included.</p>
            </section>
          </aside>
        </div>
      }
    }
  `,
  styleUrl: './booking-page.scss',
})
export class BookingPage implements OnInit {
  protected readonly selection = inject(SelectionStore);
  protected readonly store = inject(BookingStore);
  private readonly router = inject(Router);

  ngOnInit(): void {
    if (!this.selection.hasSelection()) {
      this.router.navigate(['/']);
    }
  }

  protected onConfirm(passengers: PassengerDetails[]): void {
    const sel = this.selection.selection();
    if (!sel) return;
    this.store.confirm({ flight: sel.flight, passengers });
  }

  protected startOver(): void {
    this.store.reset();
    this.selection.clear();
  }
}
