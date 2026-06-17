import { computed, inject, Injectable, signal } from '@angular/core';
import { Airport, FlightOffer, SearchCriteria, TravelDocumentType } from '../domain/models/flight.models';
import { SortOption, sortOffers } from '../domain/flight-sorting';
import { FlightGateway } from './ports/flight.gateway';

export type SearchStatus = 'idle' | 'loading' | 'success' | 'error';

/**
 * Signal-based store for the flight-search use case. Owns the search lifecycle and the client-side
 * sort: results are fetched once and re-sorted via a computed signal — no extra API call on re-sort.
 */
@Injectable({ providedIn: 'root' })
export class SearchStore {
  private readonly gateway = inject(FlightGateway);

  private readonly _status = signal<SearchStatus>('idle');
  private readonly _error = signal<string | null>(null);
  private readonly _offers = signal<readonly FlightOffer[]>([]);
  private readonly _isInternational = signal(false);
  private readonly _requiredDocument = signal<TravelDocumentType>('NationalId');
  private readonly _criteria = signal<SearchCriteria | null>(null);
  private readonly _sort = signal<SortOption>('price-asc');
  private readonly _airports = signal<readonly Airport[]>([]);

  readonly status = this._status.asReadonly();
  readonly error = this._error.asReadonly();
  readonly criteria = this._criteria.asReadonly();
  readonly sort = this._sort.asReadonly();
  readonly airports = this._airports.asReadonly();
  readonly isInternational = this._isInternational.asReadonly();
  readonly requiredDocument = this._requiredDocument.asReadonly();

  readonly resultCount = computed(() => this._offers().length);
  readonly isEmpty = computed(() => this._status() === 'success' && this._offers().length === 0);
  readonly sortedOffers = computed(() => sortOffers(this._offers(), this._sort()));

  loadAirports(): void {
    if (this._airports().length > 0) return;
    this.gateway.getAirports().subscribe({
      next: (airports) => this._airports.set(airports),
      error: () => this._airports.set([]),
    });
  }

  search(criteria: SearchCriteria): void {
    this._criteria.set(criteria);
    this._status.set('loading');
    this._error.set(null);

    this.gateway.search(criteria).subscribe({
      next: (result) => {
        this._offers.set(result.offers);
        this._isInternational.set(result.isInternational);
        this._requiredDocument.set(result.requiredDocument);
        this._status.set('success');
      },
      error: () => {
        this._offers.set([]);
        this._status.set('error');
        this._error.set('We could not load flights. Please try again.');
      },
    });
  }

  setSort(option: SortOption): void {
    this._sort.set(option);
  }
}
