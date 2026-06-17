using SkyRoute.Domain.Flights;
using SkyRoute.Integration.Abstractions;

namespace SkyRoute.Integration.GlobalAir;

/// <summary>Transport to GlobalAir. A real implementation would issue an HTTP call here.</summary>
public interface IGlobalAirClient
{
    Task<IReadOnlyList<GlobalAirFlightDto>> SearchAsync(GlobalAirSearchRequest request, CancellationToken cancellationToken);
}

/// <summary>
/// Mock GlobalAir transport: produces the airline's wire-format DTOs deterministically.
/// Swap this single class for an HttpClient-backed one to go live — nothing else changes.
/// </summary>
public sealed class MockGlobalAirClient : IGlobalAirClient
{
    private const string ProviderKey = "GlobalAir";
    private const decimal BaseFareBias = 60m; // premium full-service carrier
    private const string FlightPrefix = "GA";

    public Task<IReadOnlyList<GlobalAirFlightDto>> SearchAsync(GlobalAirSearchRequest request, CancellationToken cancellationToken)
    {
        // A real client only has the request; reconstruct what the mock schedule needs from it.
        var route = Route.FromCodes(request.Origin, request.Destination)
            ?? throw new InvalidOperationException($"GlobalAir: unknown route {request.Origin}->{request.Destination}.");
        var date = DateOnly.ParseExact(request.DepartureDate, "yyyy-MM-dd");
        var cabin = GlobalAirCabin.ToCabin(request.CabinName);

        var seeds = MockScheduleGenerator.Generate(ProviderKey, route, date, cabin, BaseFareBias);
        var cabinMultiplier = CabinFare.Multiplier(cabin);

        var dtos = seeds.Select(s => new GlobalAirFlightDto(
            FlightCode: $"{FlightPrefix}{s.Index}",
            OriginIata: request.Origin,
            DestinationIata: request.Destination,
            DepartureUtc: s.Departure.UtcDateTime.ToString("O"),
            ArrivalUtc: s.Arrival.UtcDateTime.ToString("O"),
            CabinName: request.CabinName,
            BaseFareUsd: Math.Round(s.EconomyBaseFare * cabinMultiplier, 2))).ToList();

        return Task.FromResult<IReadOnlyList<GlobalAirFlightDto>>(dtos);
    }
}
