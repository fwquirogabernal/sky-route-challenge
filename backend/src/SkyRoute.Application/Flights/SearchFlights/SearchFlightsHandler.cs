using MediatR;
using SkyRoute.Application.Abstractions;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Application.Flights.SearchFlights;

/// <summary>
/// Fans the search out to every registered <see cref="IFlightProvider"/> in parallel and merges
/// the results. Input is already validated by the pipeline, so the route resolves successfully.
/// Results are returned unsorted — the frontend owns sort order.
/// </summary>
public sealed class SearchFlightsHandler : IRequestHandler<SearchFlightsQuery, SearchFlightsResult>
{
    private readonly IEnumerable<IFlightProvider> _providers;

    public SearchFlightsHandler(IEnumerable<IFlightProvider> providers) => _providers = providers;

    public async Task<SearchFlightsResult> Handle(SearchFlightsQuery request, CancellationToken cancellationToken)
    {
        var route = Route.FromCodes(request.OriginCode, request.DestinationCode)
            ?? throw new InvalidOperationException(
                $"Route {request.OriginCode}->{request.DestinationCode} could not be resolved.");

        var criteria = new FlightSearchCriteria(route, request.DepartureDate, request.Passengers, request.Cabin);

        var perProvider = await Task.WhenAll(
            _providers.Select(p => p.SearchAsync(criteria, cancellationToken)));

        var offers = perProvider.SelectMany(o => o).ToList();

        return new SearchFlightsResult(offers, route.IsInternational, route.RequiredDocument);
    }
}
