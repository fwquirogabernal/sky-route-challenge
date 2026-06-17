import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FlightOffer } from '../../core/domain/models/flight.models';
import { bestOffers } from '../../core/domain/flight-comparison';
import { DurationPipe } from '../../shared/pipes/duration.pipe';

/** Modal that lines up the marked flights side by side, highlighting the winner per metric. */
@Component({
  selector: 'sky-compare-panel',
  imports: [CurrencyPipe, DatePipe, DurationPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '(keydown.escape)': 'close.emit()' },
  template: `
    <div class="backdrop" (click)="close.emit()"></div>
    <div class="dialog" role="dialog" aria-modal="true" aria-label="Compare flights">
      <header class="dialog__head">
        <h2>Compare flights</h2>
        <button class="icon-btn" type="button" (click)="close.emit()" aria-label="Close comparison">✕</button>
      </header>

      <div class="table-scroll">
        <table class="compare">
          <thead>
            <tr>
              <td class="corner"></td>
              @for (offer of offers(); track offer.id) {
                <th scope="col">
                  <span class="airline">{{ offer.provider }}</span>
                  <span class="flight-no tnum">{{ offer.flightNumber }}</span>
                  <button class="remove" type="button" (click)="remove.emit(offer.id)" [attr.aria-label]="'Remove ' + offer.flightNumber">✕</button>
                </th>
              }
            </tr>
          </thead>
          <tbody>
            <tr>
              <th scope="row">Departure</th>
              @for (offer of offers(); track offer.id) {
                <td class="tnum" [class.best]="offer.id === best().earliestId">
                  {{ offer.departureTime | date: 'HH:mm' }}
                  @if (offer.id === best().earliestId) { <span class="tick">earliest</span> }
                </td>
              }
            </tr>
            <tr>
              <th scope="row">Arrival</th>
              @for (offer of offers(); track offer.id) {
                <td class="tnum">{{ offer.arrivalTime | date: 'HH:mm' }}</td>
              }
            </tr>
            <tr>
              <th scope="row">Duration</th>
              @for (offer of offers(); track offer.id) {
                <td class="tnum" [class.best]="offer.id === best().fastestId">
                  {{ offer.durationMinutes | duration }}
                  @if (offer.id === best().fastestId) { <span class="tick">fastest</span> }
                </td>
              }
            </tr>
            <tr>
              <th scope="row">Cabin</th>
              @for (offer of offers(); track offer.id) {
                <td>{{ offer.cabinClass }}</td>
              }
            </tr>
            <tr>
              <th scope="row">Per person</th>
              @for (offer of offers(); track offer.id) {
                <td class="tnum">{{ offer.pricePerPassenger.amount | currency: offer.pricePerPassenger.currency }}</td>
              }
            </tr>
            <tr>
              <th scope="row">Total</th>
              @for (offer of offers(); track offer.id) {
                <td class="tnum total" [class.best]="offer.id === best().cheapestId">
                  {{ offer.totalPrice.amount | currency: offer.totalPrice.currency }}
                  @if (offer.id === best().cheapestId) { <span class="tick">cheapest</span> }
                </td>
              }
            </tr>
            <tr>
              <th scope="row" class="sr-only">Action</th>
              @for (offer of offers(); track offer.id) {
                <td>
                  <button class="btn btn-primary select" type="button" (click)="select.emit(offer)">Select</button>
                </td>
              }
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  `,
  styleUrl: './compare-panel.scss',
})
export class ComparePanel {
  readonly offers = input.required<readonly FlightOffer[]>();
  readonly close = output<void>();
  readonly remove = output<string>();
  readonly select = output<FlightOffer>();

  readonly best = computed(() => bestOffers(this.offers()));
}
