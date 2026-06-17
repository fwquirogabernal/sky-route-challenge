using SkyRoute.Domain.Common;

namespace SkyRoute.Domain.Flights;

/// <summary>
/// A single priced flight result returned by a provider for a search. The provider has
/// already applied its own pricing rule, so <see cref="PricePerPassenger"/> is the final
/// per-passenger fare. <see cref="TotalPrice"/> is the combined price for all passengers.
/// </summary>
public sealed record FlightOffer
{
    public required string Id { get; init; }
    public required string Provider { get; init; }
    public required string FlightNumber { get; init; }
    public required Route Route { get; init; }
    public required DateTimeOffset DepartureTime { get; init; }
    public required DateTimeOffset ArrivalTime { get; init; }
    public required CabinClass CabinClass { get; init; }
    public required int PassengerCount { get; init; }
    public required Money PricePerPassenger { get; init; }

    public TimeSpan Duration => ArrivalTime - DepartureTime;

    public Money TotalPrice => PricePerPassenger * PassengerCount;
}
