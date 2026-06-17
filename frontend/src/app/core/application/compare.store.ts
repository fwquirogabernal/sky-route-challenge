import { computed, Injectable, signal } from '@angular/core';
import { FlightOffer } from '../domain/models/flight.models';

/** Max flights a user can line up side by side. */
export const MAX_COMPARE = 3;

/**
 * Holds the set of flights the user picked to compare. Independent from the booking selection:
 * comparing is exploratory, selecting is committing.
 */
@Injectable({ providedIn: 'root' })
export class CompareStore {
  private readonly _offers = signal<readonly FlightOffer[]>([]);

  readonly offers = this._offers.asReadonly();
  readonly count = computed(() => this._offers().length);
  readonly ids = computed(() => new Set(this._offers().map((o) => o.id)));
  readonly canCompare = computed(() => this._offers().length >= 2);
  readonly isFull = computed(() => this._offers().length >= MAX_COMPARE);

  toggle(offer: FlightOffer): void {
    const current = this._offers();
    if (current.some((o) => o.id === offer.id)) {
      this._offers.set(current.filter((o) => o.id !== offer.id));
    } else if (current.length < MAX_COMPARE) {
      this._offers.set([...current, offer]);
    }
  }

  remove(id: string): void {
    this._offers.set(this._offers().filter((o) => o.id !== id));
  }

  clear(): void {
    this._offers.set([]);
  }
}
