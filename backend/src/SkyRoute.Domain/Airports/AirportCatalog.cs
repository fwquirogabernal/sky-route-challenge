using System.Collections.ObjectModel;

namespace SkyRoute.Domain.Airports;

/// <summary>
/// Hardcoded airport reference data (the challenge does not require a live airport API).
/// This is the single source of truth for both the search dropdowns and the
/// domestic/international classification, so the two can never drift apart.
/// </summary>
public static class AirportCatalog
{
    public static readonly ReadOnlyCollection<Airport> All = new(new[]
    {
        // United States
        new Airport("JFK", "John F. Kennedy International", "New York", "US"),
        new Airport("LAX", "Los Angeles International", "Los Angeles", "US"),
        new Airport("MIA", "Miami International", "Miami", "US"),
        // United Kingdom
        new Airport("LHR", "Heathrow", "London", "GB"),
        new Airport("MAN", "Manchester", "Manchester", "GB"),
        // France
        new Airport("CDG", "Charles de Gaulle", "Paris", "FR"),
    });

    public static Airport? Find(string code) =>
        All.FirstOrDefault(a => string.Equals(a.Code, code, StringComparison.OrdinalIgnoreCase));

    public static bool Exists(string code) => Find(code) is not null;
}
