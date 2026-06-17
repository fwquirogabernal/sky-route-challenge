import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../application/api.config';
import { BookingGateway } from '../../application/ports/booking.gateway';
import { BookingConfirmation, BookingRequest } from '../../domain/models/booking.models';
import { toCreateBookingRequest } from './booking.dtos';

@Injectable()
export class BookingHttpGateway extends BookingGateway {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  create(request: BookingRequest): Observable<BookingConfirmation> {
    return this.http.post<BookingConfirmation>(
      `${this.baseUrl}/api/bookings`,
      toCreateBookingRequest(request),
    );
  }
}
