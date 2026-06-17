import { FlightOffer, Money, TravelDocumentType } from './flight.models';

export interface PassengerDetails {
  readonly fullName: string;
  readonly email: string;
  readonly documentNumber: string;
}

/** Everything needed to confirm a booking for a selected flight. */
export interface BookingRequest {
  readonly flight: FlightOffer;
  readonly passengers: readonly PassengerDetails[];
}

export interface BookingConfirmation {
  readonly reference: string;
  readonly totalPrice: Money;
  readonly passengers: number;
}

/** A flight the user picked, plus the route context needed by the booking screen. */
export interface FlightSelection {
  readonly flight: FlightOffer;
  readonly isInternational: boolean;
  readonly requiredDocument: TravelDocumentType;
}
