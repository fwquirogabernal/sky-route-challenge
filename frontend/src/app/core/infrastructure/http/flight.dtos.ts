import { FlightOffer, SearchResult } from '../../domain/models/flight.models';

/**
 * Backend wire shapes for flight search. Today they line up closely with the domain, but keeping
 * the DTO + mapper seam means a backend contract change is absorbed here, not across the app.
 */
export interface SearchResultDto {
  offers: FlightOffer[];
  isInternational: boolean;
  requiredDocument: SearchResult['requiredDocument'];
}

export function toSearchResult(dto: SearchResultDto): SearchResult {
  return {
    offers: dto.offers.map(toFlightOffer),
    isInternational: dto.isInternational,
    requiredDocument: dto.requiredDocument,
  };
}

function toFlightOffer(dto: FlightOffer): FlightOffer {
  // 1:1 today; explicit mapping keeps the boundary honest if the contract diverges.
  return { ...dto };
}
