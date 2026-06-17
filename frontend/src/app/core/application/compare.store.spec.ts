import { CompareStore, MAX_COMPARE } from './compare.store';
import { FlightOffer } from '../domain/models/flight.models';

function offer(id: string): FlightOffer {
  return {
    id,
    provider: 'GlobalAir',
    flightNumber: id,
    originCode: 'JFK',
    destinationCode: 'LHR',
    departureTime: '2030-01-01T09:00:00Z',
    arrivalTime: '2030-01-01T16:00:00Z',
    durationMinutes: 420,
    cabinClass: 'Economy',
    passengers: 1,
    pricePerPassenger: { amount: 100, currency: 'USD' },
    totalPrice: { amount: 100, currency: 'USD' },
  };
}

describe('CompareStore', () => {
  it('toggles offers in and out', () => {
    const store = new CompareStore();
    store.toggle(offer('A'));
    expect(store.count()).toBe(1);
    expect(store.ids().has('A')).toBe(true);

    store.toggle(offer('A'));
    expect(store.count()).toBe(0);
  });

  it('needs at least two to compare', () => {
    const store = new CompareStore();
    store.toggle(offer('A'));
    expect(store.canCompare()).toBe(false);
    store.toggle(offer('B'));
    expect(store.canCompare()).toBe(true);
  });

  it(`caps selection at ${MAX_COMPARE}`, () => {
    const store = new CompareStore();
    ['A', 'B', 'C', 'D'].forEach((id) => store.toggle(offer(id)));
    expect(store.count()).toBe(MAX_COMPARE);
    expect(store.isFull()).toBe(true);
    expect(store.ids().has('D')).toBe(false);
  });

  it('clears all', () => {
    const store = new CompareStore();
    store.toggle(offer('A'));
    store.toggle(offer('B'));
    store.clear();
    expect(store.count()).toBe(0);
  });
});
