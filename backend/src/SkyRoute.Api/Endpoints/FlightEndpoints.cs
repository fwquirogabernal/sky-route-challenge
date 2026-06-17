using MediatR;
using SkyRoute.Api.Contracts;
using SkyRoute.Domain.Airports;

namespace SkyRoute.Api.Endpoints;

public static class FlightEndpoints
{
    public static IEndpointRouteBuilder MapFlightEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api").WithTags("Flights");

        group.MapGet("/airports", () =>
            {
                var airports = AirportCatalog.All
                    .Select(a => new AirportResponse(a.Code, a.Name, a.City, a.Country))
                    .ToList();
                return Results.Ok(airports);
            })
            .WithName("GetAirports")
            .WithSummary("List the airports available for search (single source of truth).");

        group.MapPost("/flights/search", async (
                SearchFlightsRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(request.ToQuery(), cancellationToken);
                return Results.Ok(result.ToResponse());
            })
            .WithName("SearchFlights")
            .WithSummary("Search flights across all providers. Results are returned unsorted; sort client-side.");

        return app;
    }
}
