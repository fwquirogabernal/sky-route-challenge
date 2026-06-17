using SkyRoute.Domain.Common;

namespace SkyRoute.Domain.Pricing;

/// <summary>
/// GlobalAir: base fare + 15% fuel surcharge, final price always rounded to 2 decimals.
/// </summary>
public sealed class GlobalAirPricingStrategy : IPricingStrategy
{
    private const decimal FuelSurcharge = 0.15m;

    public Money CalculateFinalFare(Money baseFare)
    {
        var withSurcharge = baseFare with { Amount = baseFare.Amount * (1m + FuelSurcharge) };
        return withSurcharge.RoundTo(2);
    }
}
