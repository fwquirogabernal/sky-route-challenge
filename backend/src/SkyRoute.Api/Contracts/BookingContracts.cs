using SkyRoute.Domain.Flights;

namespace SkyRoute.Api.Contracts;

public sealed record PassengerRequest(string FullName, string Email, string DocumentNumber);

public sealed record CreateBookingRequest(
    string Origin,
    string Destination,
    string Provider,
    string FlightNumber,
    DateTimeOffset DepartureTime,
    DateTimeOffset ArrivalTime,
    CabinClass Cabin,
    int Passengers,
    decimal PricePerPassenger,
    IReadOnlyList<PassengerRequest> PassengerDetails);

public sealed record CreateBookingResponse(
    string Reference,
    MoneyResponse TotalPrice,
    int Passengers);
