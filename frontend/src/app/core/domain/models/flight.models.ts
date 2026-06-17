/**
 * Domain models — framework-agnostic. These mirror the backend's public contract but belong to
 * the frontend's own domain; HTTP DTOs are mapped into these in the infrastructure layer.
 */

export type CabinClass = 'Economy' | 'Business' | 'First';

export type TravelDocumentType = 'NationalId' | 'Passport';

export const CABIN_CLASSES: readonly CabinClass[] = ['Economy', 'Business', 'First'];

export interface Airport {
  readonly code: string;
  readonly name: string;
  readonly city: string;
  readonly country: string;
}

export interface Money {
  readonly amount: number;
  readonly currency: string;
}

export interface SearchCriteria {
  readonly origin: string;
  readonly destination: string;
  readonly departureDate: string; // ISO yyyy-MM-dd
  readonly passengers: number;
  readonly cabin: CabinClass;
}

export interface FlightOffer {
  readonly id: string;
  readonly provider: string;
  readonly flightNumber: string;
  readonly originCode: string;
  readonly destinationCode: string;
  readonly departureTime: string; // ISO
  readonly arrivalTime: string; // ISO
  readonly durationMinutes: number;
  readonly cabinClass: CabinClass;
  readonly passengers: number;
  readonly pricePerPassenger: Money;
  readonly totalPrice: Money;
}

export interface SearchResult {
  readonly offers: readonly FlightOffer[];
  readonly isInternational: boolean;
  readonly requiredDocument: TravelDocumentType;
}
