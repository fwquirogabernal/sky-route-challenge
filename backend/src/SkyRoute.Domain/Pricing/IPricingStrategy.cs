using SkyRoute.Domain.Common;

namespace SkyRoute.Domain.Pricing;

/// <summary>
/// Per-provider rule that turns a raw base fare into the final per-passenger fare shown to
/// users. Each airline provider owns its own implementation; adding a new provider means
/// adding a new strategy without touching existing ones (open/closed).
/// </summary>
public interface IPricingStrategy
{
    Money CalculateFinalFare(Money baseFare);
}
