using SkyRoute.Domain.Common;

namespace SkyRoute.Domain.Pricing;

/// <summary>
/// BudgetWings: base fare − 10% promotional discount (applied to the base fare only),
/// with a price floor of $29.99. Final price rounded to 2 decimals.
/// </summary>
public sealed class BudgetWingsPricingStrategy : IPricingStrategy
{
    private const decimal PromoDiscount = 0.10m;
    private const decimal MinimumFare = 29.99m;

    public Money CalculateFinalFare(Money baseFare)
    {
        var discounted = baseFare.Amount * (1m - PromoDiscount);
        var floored = Math.Max(discounted, MinimumFare);
        return (baseFare with { Amount = floored }).RoundTo(2);
    }
}
