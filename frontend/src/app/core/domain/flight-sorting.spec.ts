import { FlightOffer } from './models/flight.models';
import { sortOffers } from './flight-sorting';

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

describe('sortOffers', () => {
  const a = offer('A', 300, 420, '2030-01-01T12:00:00Z');
  const b = offer('B', 100, 600, '2030-01-01T06:00:00Z');
  const c = offer('C', 200, 300, '2030-01-01T18:00:00Z');
  const offers = [a, b, c];

  it('sorts by price ascending', () => {
    expect(sortOffers(offers, 'price-asc').map((o) => o.id)).toEqual(['B', 'C', 'A']);
  });

  it('sorts by price descending', () => {
    expect(sortOffers(offers, 'price-desc').map((o) => o.id)).toEqual(['A', 'C', 'B']);
  });

  it('sorts by shortest duration', () => {
    expect(sortOffers(offers, 'duration-asc').map((o) => o.id)).toEqual(['C', 'A', 'B']);
  });

  it('sorts by earliest departure', () => {
    expect(sortOffers(offers, 'departure-asc').map((o) => o.id)).toEqual(['B', 'A', 'C']);
  });

  it('does not mutate the input array', () => {
    sortOffers(offers, 'price-asc');
    expect(offers.map((o) => o.id)).toEqual(['A', 'B', 'C']);
  });
});
