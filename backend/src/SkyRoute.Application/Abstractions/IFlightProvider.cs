using SkyRoute.Application.Flights;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Application.Abstractions;

/// <summary>
/// Port for an airline provider. Each integration (GlobalAir, BudgetWings, future providers)
/// implements this and applies its own pricing rule, returning already-priced offers.
/// Registering a new provider in DI is all that's needed to include it in aggregated search.
/// </summary>
public interface IFlightProvider
{
    string Name { get; }

    Task<IReadOnlyList<FlightOffer>> SearchAsync(FlightSearchCriteria criteria, CancellationToken cancellationToken);
}
