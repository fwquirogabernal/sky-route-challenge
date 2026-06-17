import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { API_BASE_URL } from '../../application/api.config';
import { FlightGateway } from '../../application/ports/flight.gateway';
import { Airport, SearchCriteria, SearchResult } from '../../domain/models/flight.models';
import { SearchResultDto, toSearchResult } from './flight.dtos';

@Injectable()
export class FlightHttpGateway extends FlightGateway {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  getAirports(): Observable<Airport[]> {
    return this.http.get<Airport[]>(`${this.baseUrl}/api/airports`);
  }

  search(criteria: SearchCriteria): Observable<SearchResult> {
    return this.http
      .post<SearchResultDto>(`${this.baseUrl}/api/flights/search`, criteria)
      .pipe(map(toSearchResult));
  }
}
