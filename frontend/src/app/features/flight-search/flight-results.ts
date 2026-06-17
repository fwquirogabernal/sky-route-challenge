import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FlightOffer } from '../../core/domain/models/flight.models';
import { SortOption, SORT_CHOICES } from '../../core/domain/flight-sorting';
import { bestOffers } from '../../core/domain/flight-comparison';
import { DurationPipe } from '../../shared/pipes/duration.pipe';

@Component({
  selector: 'sky-flight-results',
  imports: [CurrencyPipe, DatePipe, DurationPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="toolbar">
      <p class="count"><strong>{{ offers().length }}</strong> flights found</p>
      <label class="sort">
        <span class="eyebrow">Sort</span>
        <select class="control" [value]="sort()" (change)="onSort($event)" aria-label="Sort flights">
          @for (choice of sortChoices; track choice.value) {
            <option [value]="choice.value">{{ choice.label }}</option>
          }
        </select>
      </label>
    </div>

    <ul class="offers" role="list">
      @for (offer of offers(); track offer.id; let i = $index) {
        @let isCompared = comparedIds().has(offer.id);
        <li class="offer" [class.is-compared]="isCompared" [style.animation-delay.ms]="i * 45">
          <div class="offer__airline">
            <span class="avatar" aria-hidden="true">{{ initials(offer.provider) }}</span>
            <div>
              <p class="airline-name">{{ offer.provider }}</p>
              <p class="flight-no tnum">{{ offer.flightNumber }}</p>
            </div>
            <div class="badges">
              @if (offer.id === best().cheapestId) { <span class="badge badge--cheap">Cheapest</span> }
              @if (offer.id === best().fastestId) { <span class="badge badge--fast">Fastest</span> }
            </div>
          </div>

          <div class="offer__journey">
            <div class="endpoint">
              <span class="time tnum">{{ offer.departureTime | date: 'HH:mm' }}</span>
              <span class="code">{{ offer.originCode }}</span>
            </div>
            <div class="path" aria-hidden="true">
              <span class="path__dur tnum">{{ offer.durationMinutes | duration }}</span>
              <span class="path__line"><i class="plane">✈</i></span>
              <span class="path__cabin">{{ offer.cabinClass }}</span>
            </div>
            <div class="endpoint endpoint--end">
              <span class="time tnum">
                {{ offer.arrivalTime | date: 'HH:mm' }}@if (dayOffset(offer); as d) {<sup class="day-offset" [attr.title]="'Arrives ' + d + ' day(s) later'">+{{ d }}</sup>}
              </span>
              <span class="code">{{ offer.destinationCode }}</span>
            </div>
          </div>

          <div class="offer__price">
            <p class="total tnum">{{ offer.totalPrice.amount | currency: offer.totalPrice.currency }}</p>
            <p class="per tnum">
              {{ offer.pricePerPassenger.amount | currency: offer.pricePerPassenger.currency }} / person
            </p>
            <div class="offer__actions">
              <label class="compare-toggle" [class.is-disabled]="!isCompared && compareFull()">
                <input
                  type="checkbox"
                  [checked]="isCompared"
                  [disabled]="!isCompared && compareFull()"
                  (change)="compareToggle.emit(offer)"
                />
                Compare
              </label>
              <button class="btn btn-primary select" type="button" (click)="select.emit(offer)">
                Select
              </button>
            </div>
          </div>
        </li>
      }
    </ul>
  `,
  styleUrl: './flight-results.scss',
})
export class FlightResults {
  readonly offers = input.required<readonly FlightOffer[]>();
  readonly sort = input.required<SortOption>();
  readonly comparedIds = input<ReadonlySet<string>>(new Set());
  readonly compareFull = input(false);

  readonly sortChange = output<SortOption>();
  readonly select = output<FlightOffer>();
  readonly compareToggle = output<FlightOffer>();

  readonly sortChoices = SORT_CHOICES;
  readonly best = computed(() => bestOffers(this.offers()));

  /** Calendar days the arrival falls after departure (0 same day, 1 = next day). */
  protected dayOffset(o: FlightOffer): number {
    const dep = new Date(o.departureTime);
    const arr = new Date(o.arrivalTime);
    const d0 = Date.UTC(dep.getFullYear(), dep.getMonth(), dep.getDate());
    const d1 = Date.UTC(arr.getFullYear(), arr.getMonth(), arr.getDate());
    return Math.round((d1 - d0) / 86_400_000);
  }

  protected initials(provider: string): string {
    return provider
      .split(/(?=[A-Z])|\s+/)
      .map((w) => w[0])
      .join('')
      .slice(0, 2)
      .toUpperCase();
  }

  protected onSort(event: Event): void {
    this.sortChange.emit((event.target as HTMLSelectElement).value as SortOption);
  }
}
