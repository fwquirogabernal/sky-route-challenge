using SkyRoute.Domain.Flights;

namespace SkyRoute.Api.Contracts;

public sealed record AirportResponse(string Code, string Name, string City, string Country);

public sealed record SearchFlightsRequest(
    string Origin,
    string Destination,
    DateOnly DepartureDate,
    int Passengers,
    CabinClass Cabin);

public sealed record MoneyResponse(decimal Amount, string Currency);

public sealed record FlightOfferResponse(
    string Id,
    string Provider,
    string FlightNumber,
    string OriginCode,
    string DestinationCode,
    DateTimeOffset DepartureTime,
    DateTimeOffset ArrivalTime,
    int DurationMinutes,
    CabinClass CabinClass,
    int Passengers,
    MoneyResponse PricePerPassenger,
    MoneyResponse TotalPrice);

public sealed record SearchFlightsResponse(
    IReadOnlyList<FlightOfferResponse> Offers,
    bool IsInternational,
    TravelDocumentType RequiredDocument);
