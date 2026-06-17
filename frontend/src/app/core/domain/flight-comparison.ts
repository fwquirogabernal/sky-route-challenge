import { FlightOffer } from './models/flight.models';

export interface BestOffers {
  readonly cheapestId: string | null;
  readonly fastestId: string | null;
  readonly earliestId: string | null;
}

function extremeId(offers: readonly FlightOffer[], metric: (o: FlightOffer) => number): string | null {
  if (offers.length === 0) return null;
  return offers.reduce((best, o) => (metric(o) < metric(best) ? o : best)).id;
}

/** Pure: identifies the winning offer for each comparable metric (ties resolve to the first). */
export function bestOffers(offers: readonly FlightOffer[]): BestOffers {
  return {
    cheapestId: extremeId(offers, (o) => o.totalPrice.amount),
    fastestId: extremeId(offers, (o) => o.durationMinutes),
    earliestId: extremeId(offers, (o) => new Date(o.departureTime).getTime()),
  };
}
