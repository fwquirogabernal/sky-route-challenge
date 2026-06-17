import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideHttpClient, withFetch } from '@angular/common/http';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { environment } from '../environments/environment';
import { API_BASE_URL } from './core/application/api.config';
import { FlightGateway } from './core/application/ports/flight.gateway';
import { BookingGateway } from './core/application/ports/booking.gateway';
import { FlightHttpGateway } from './core/infrastructure/http/flight-http.gateway';
import { BookingHttpGateway } from './core/infrastructure/http/booking-http.gateway';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(withFetch()),

    // Compose the clean-architecture boundary: bind ports to their HTTP adapters.
    { provide: API_BASE_URL, useValue: environment.apiBaseUrl },
    { provide: FlightGateway, useClass: FlightHttpGateway },
    { provide: BookingGateway, useClass: BookingHttpGateway },
  ],
};
