using SkyRoute.Domain.Flights;

namespace SkyRoute.Application.Flights;

/// <summary>
/// Normalized, already-validated search input handed to providers. The raw request strings
/// have been resolved into a domain <see cref="Route"/> by the time a provider sees this.
/// </summary>
public sealed record FlightSearchCriteria(
    Route Route,
    DateOnly DepartureDate,
    int Passengers,
    CabinClass Cabin);
