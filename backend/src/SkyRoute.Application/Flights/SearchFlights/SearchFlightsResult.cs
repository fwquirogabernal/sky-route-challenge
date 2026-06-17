using SkyRoute.Domain.Flights;

namespace SkyRoute.Application.Flights.SearchFlights;

/// <summary>
/// Search results. <see cref="IsInternational"/> / <see cref="RequiredDocument"/> are surfaced
/// so the booking UI knows whether to ask for a Passport or a National ID without re-deriving it.
/// </summary>
public sealed record SearchFlightsResult(
    IReadOnlyList<FlightOffer> Offers,
    bool IsInternational,
    TravelDocumentType RequiredDocument);
