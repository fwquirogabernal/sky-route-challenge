import { computed, Injectable, signal } from '@angular/core';
import { FlightSelection } from '../domain/models/booking.models';

/**
 * Holds the flight the user selected for booking, plus the route context (international /
 * required document) the booking screen needs. Cleared after a successful booking.
 */
@Injectable({ providedIn: 'root' })
export class SelectionStore {
  private readonly _selection = signal<FlightSelection | null>(null);

  readonly selection = this._selection.asReadonly();
  readonly hasSelection = computed(() => this._selection() !== null);

  select(selection: FlightSelection): void {
    this._selection.set(selection);
  }

  clear(): void {
    this._selection.set(null);
  }
}
