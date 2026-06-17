import { inject, Injectable, signal } from '@angular/core';
import { BookingGateway } from './ports/booking.gateway';
import { BookingConfirmation, BookingRequest } from '../domain/models/booking.models';

export type BookingStatus = 'idle' | 'submitting' | 'success' | 'error';

@Injectable({ providedIn: 'root' })
export class BookingStore {
  private readonly gateway = inject(BookingGateway);

  private readonly _status = signal<BookingStatus>('idle');
  private readonly _error = signal<string | null>(null);
  private readonly _confirmation = signal<BookingConfirmation | null>(null);

  readonly status = this._status.asReadonly();
  readonly error = this._error.asReadonly();
  readonly confirmation = this._confirmation.asReadonly();

  confirm(request: BookingRequest): void {
    this._status.set('submitting');
    this._error.set(null);

    this.gateway.create(request).subscribe({
      next: (confirmation) => {
        this._confirmation.set(confirmation);
        this._status.set('success');
      },
      error: () => {
        this._status.set('error');
        this._error.set('We could not confirm your booking. Please try again.');
      },
    });
  }

  reset(): void {
    this._status.set('idle');
    this._error.set(null);
    this._confirmation.set(null);
  }
}
