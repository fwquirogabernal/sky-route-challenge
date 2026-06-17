using SkyRoute.Domain.Flights;

namespace SkyRoute.Integration.Abstractions;

/// <summary>Cabin price multiplier applied to the economy base fare before a provider's pricing rule.</summary>
public static class CabinFare
{
    public static decimal Multiplier(CabinClass cabin) => cabin switch
    {
        CabinClass.Economy => 1.0m,
        CabinClass.Business => 2.5m,
        CabinClass.First => 4.0m,
        _ => 1.0m,
    };
}
