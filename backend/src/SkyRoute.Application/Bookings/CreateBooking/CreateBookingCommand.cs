using MediatR;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Application.Bookings.CreateBooking;

/// <summary>
/// Confirms a booking for a previously-searched flight. The selected offer is echoed back by
/// the client (the mock providers don't persist offers); see README for the trade-off this implies.
/// </summary>
public sealed record CreateBookingCommand(
    string OriginCode,
    string DestinationCode,
    string Provider,
    string FlightNumber,
    DateTimeOffset DepartureTime,
    DateTimeOffset ArrivalTime,
    CabinClass Cabin,
    int Passengers,
    decimal PricePerPassenger,
    IReadOnlyList<PassengerDetails> PassengerDetails) : IRequest<CreateBookingResult>;

/// <summary>Per-passenger details captured by the booking form.</summary>
public sealed record PassengerDetails(string FullName, string Email, string DocumentNumber);
