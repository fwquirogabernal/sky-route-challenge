using SkyRoute.Domain.Airports;

namespace SkyRoute.Domain.Flights;

/// <summary>
/// A directed origin-to-destination pair. Encapsulates the domestic/international rule:
/// the journey is international when the two airports are in different countries, which
/// determines the required travel document.
/// </summary>
public sealed record Route
{
    public Airport Origin { get; }
    public Airport Destination { get; }

    public Route(Airport origin, Airport destination)
    {
        ArgumentNullException.ThrowIfNull(origin);
        ArgumentNullException.ThrowIfNull(destination);
        if (origin.Code == destination.Code)
            throw new ArgumentException("Origin and destination must differ.", nameof(destination));

        Origin = origin;
        Destination = destination;
    }

    public bool IsInternational =>
        !string.Equals(Origin.Country, Destination.Country, StringComparison.OrdinalIgnoreCase);

    public TravelDocumentType RequiredDocument =>
        IsInternational ? TravelDocumentType.Passport : TravelDocumentType.NationalId;

    /// <summary>Resolve a route from airport codes against the catalog. Returns null if either code is unknown.</summary>
    public static Route? FromCodes(string originCode, string destinationCode)
    {
        var origin = AirportCatalog.Find(originCode);
        var destination = AirportCatalog.Find(destinationCode);
        if (origin is null || destination is null || origin.Code == destination.Code)
            return null;

        return new Route(origin, destination);
    }
}
