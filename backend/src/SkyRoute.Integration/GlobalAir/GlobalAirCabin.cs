using SkyRoute.Domain.Flights;

namespace SkyRoute.Integration.GlobalAir;

/// <summary>Translates between our domain cabin and GlobalAir's textual cabin names (their vocabulary).</summary>
internal static class GlobalAirCabin
{
    public static string ToName(CabinClass cabin) => cabin switch
    {
        CabinClass.Economy => "ECONOMY",
        CabinClass.Business => "BUSINESS",
        CabinClass.First => "FIRST",
        _ => "ECONOMY",
    };

    public static CabinClass ToCabin(string name) => name?.Trim().ToUpperInvariant() switch
    {
        "BUSINESS" => CabinClass.Business,
        "FIRST" => CabinClass.First,
        _ => CabinClass.Economy,
    };
}
