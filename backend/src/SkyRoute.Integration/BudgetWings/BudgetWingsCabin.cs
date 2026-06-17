using SkyRoute.Domain.Flights;

namespace SkyRoute.Integration.BudgetWings;

/// <summary>Translates between our domain cabin and BudgetWings' numeric cabin codes.</summary>
internal static class BudgetWingsCabin
{
    public static int ToCode(CabinClass cabin) => cabin switch
    {
        CabinClass.Economy => 1,
        CabinClass.Business => 2,
        CabinClass.First => 3,
        _ => 1,
    };

    public static CabinClass ToCabin(int code) => code switch
    {
        2 => CabinClass.Business,
        3 => CabinClass.First,
        _ => CabinClass.Economy,
    };
}
