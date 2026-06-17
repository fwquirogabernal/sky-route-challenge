using SkyRoute.Application.Abstractions;
using SkyRoute.Application.Flights;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Integration.BudgetWings;

/// <summary>BudgetWings adapter implementing the application port.</summary>
public sealed class BudgetWingsProvider : IFlightProvider
{
    private readonly IBudgetWingsClient _client;

    public BudgetWingsProvider(IBudgetWingsClient client) => _client = client;

    public string Name => "BudgetWings";

    public async Task<IReadOnlyList<FlightOffer>> SearchAsync(FlightSearchCriteria criteria, CancellationToken cancellationToken)
    {
        var request = new BudgetWingsSearchRequest(
            criteria.Route.Origin.Code,
            criteria.Route.Destination.Code,
            criteria.DepartureDate.ToString("yyyy-MM-dd"),
            BudgetWingsCabin.ToCode(criteria.Cabin));

        var dtos = await _client.SearchAsync(request, cancellationToken);

        return dtos.Select(d => BudgetWingsMapper.ToOffer(d, criteria.Route, criteria.Passengers)).ToList();
    }
}
