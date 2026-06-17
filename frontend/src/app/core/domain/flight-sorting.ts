import { FlightOffer } from './models/flight.models';

export type SortOption =
  | 'price-asc'
  | 'price-desc'
  | 'duration-asc'
  | 'departure-asc';

export interface SortChoice {
  readonly value: SortOption;
  readonly label: string;
}

export const SORT_CHOICES: readonly SortChoice[] = [
  { value: 'price-asc', label: 'Price: low to high' },
  { value: 'price-desc', label: 'Price: high to low' },
  { value: 'duration-asc', label: 'Duration: shortest' },
  { value: 'departure-asc', label: 'Departure: earliest' },
];

const comparators: Record<SortOption, (a: FlightOffer, b: FlightOffer) => number> = {
  'price-asc': (a, b) => a.totalPrice.amount - b.totalPrice.amount,
  'price-desc': (a, b) => b.totalPrice.amount - a.totalPrice.amount,
  'duration-asc': (a, b) => a.durationMinutes - b.durationMinutes,
  'departure-asc': (a, b) =>
    new Date(a.departureTime).getTime() - new Date(b.departureTime).getTime(),
};

/** Pure, immutable sort — returns a new array. Sorting happens client-side; no API call. */
export function sortOffers(offers: readonly FlightOffer[], by: SortOption): FlightOffer[] {
  return [...offers].sort(comparators[by]);
}
