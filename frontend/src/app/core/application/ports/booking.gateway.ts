import { Observable } from 'rxjs';
import { BookingConfirmation, BookingRequest } from '../../domain/models/booking.models';

/** Port for creating bookings. Implemented over HTTP in infrastructure. */
export abstract class BookingGateway {
  abstract create(request: BookingRequest): Observable<BookingConfirmation>;
}
