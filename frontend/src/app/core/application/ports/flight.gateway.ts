import { Observable } from 'rxjs';
import { Airport, SearchCriteria, SearchResult } from '../../domain/models/flight.models';

/**
 * Port for flight data. The application/presentation layers depend on this abstraction; the HTTP
 * implementation lives in infrastructure and is bound in app.config. Used as an Angular DI token.
 */
export abstract class FlightGateway {
  abstract getAirports(): Observable<Airport[]>;
  abstract search(criteria: SearchCriteria): Observable<SearchResult>;
}
