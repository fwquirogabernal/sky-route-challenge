using MediatR;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Application.Flights.SearchFlights;

/// <summary>
/// Query to search for flights across all providers. Sorting is intentionally NOT a parameter:
/// the API returns the full result set once and the frontend re-sorts client-side.
/// </summary>
public sealed record SearchFlightsQuery(
    string OriginCode,
    string DestinationCode,
    DateOnly DepartureDate,
    int Passengers,
    CabinClass Cabin) : IRequest<SearchFlightsResult>;
