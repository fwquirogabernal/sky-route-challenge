using SkyRoute.Application.Abstractions;
using SkyRoute.Application.Flights;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Integration.GlobalAir;

/// <summary>
/// GlobalAir adapter implementing the application port. Orchestrates: build the provider request
/// from our criteria, call the transport, map the response back into domain offers.
/// </summary>
public sealed class GlobalAirProvider : IFlightProvider
{
    private readonly IGlobalAirClient _client;

    public GlobalAirProvider(IGlobalAirClient client) => _client = client;

    public string Name => "GlobalAir";

    public async Task<IReadOnlyList<FlightOffer>> SearchAsync(FlightSearchCriteria criteria, CancellationToken cancellationToken)
    {
        var request = new GlobalAirSearchRequest(
            criteria.Route.Origin.Code,
            criteria.Route.Destination.Code,
            criteria.DepartureDate.ToString("yyyy-MM-dd"),
            GlobalAirCabin.ToName(criteria.Cabin));

        var dtos = await _client.SearchAsync(request, cancellationToken);

        return dtos.Select(d => GlobalAirMapper.ToOffer(d, criteria.Route, criteria.Passengers)).ToList();
    }
}
