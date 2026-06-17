import { FlightOffer } from './models/flight.models';
import { bestOffers } from './flight-comparison';

function offer(id: string, total: number, durationMinutes: number, departIso: string): FlightOffer {
  return {
    id,
    provider: 'GlobalAir',
    flightNumber: id,
    originCode: 'JFK',
    destinationCode: 'LHR',
    departureTime: departIso,
    arrivalTime: departIso,
    durationMinutes,
    cabinClass: 'Economy',
    passengers: 1,
    pricePerPassenger: { amount: total, currency: 'USD' },
    totalPrice: { amount: total, currency: 'USD' },
  };
}

describe('bestOffers', () => {
  it('finds the cheapest, fastest and earliest offers', () => {
    const a = offer('A', 300, 420, '2030-01-01T12:00:00Z');
    const b = offer('B', 100, 600, '2030-01-01T06:00:00Z');
    const c = offer('C', 200, 300, '2030-01-01T18:00:00Z');

    const best = bestOffers([a, b, c]);

    expect(best.cheapestId).toBe('B');
    expect(best.fastestId).toBe('C');
    expect(best.earliestId).toBe('B');
  });

  it('returns nulls for an empty list', () => {
    expect(bestOffers([])).toEqual({ cheapestId: null, fastestId: null, earliestId: null });
  });
});
