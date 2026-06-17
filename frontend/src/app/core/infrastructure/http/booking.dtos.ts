import { BookingRequest } from '../../domain/models/booking.models';
import { CabinClass } from '../../domain/models/flight.models';

/** Matches the backend's CreateBookingRequest. The selected offer is echoed back (see backend README). */
export interface CreateBookingRequestDto {
  origin: string;
  destination: string;
  provider: string;
  flightNumber: string;
  departureTime: string;
  arrivalTime: string;
  cabin: CabinClass;
  passengers: number;
  pricePerPassenger: number;
  passengerDetails: {
    fullName: string;
    email: string;
    documentNumber: string;
  }[];
}

export function toCreateBookingRequest(request: BookingRequest): CreateBookingRequestDto {
  const { flight } = request;
  return {
    origin: flight.originCode,
    destination: flight.destinationCode,
    provider: flight.provider,
    flightNumber: flight.flightNumber,
    departureTime: flight.departureTime,
    arrivalTime: flight.arrivalTime,
    cabin: flight.cabinClass,
    passengers: flight.passengers,
    pricePerPassenger: flight.pricePerPassenger.amount,
    passengerDetails: request.passengers.map((p) => ({
      fullName: p.fullName,
      email: p.email,
      documentNumber: p.documentNumber,
    })),
  };
}
