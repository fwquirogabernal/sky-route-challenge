using SkyRoute.Domain.Flights;

namespace SkyRoute.Integration.Abstractions;

/// <summary>A neutral, provider-agnostic flight seed. Each provider's mock client projects this
/// into its own external DTO shape, so the deterministic generation logic isn't duplicated.</summary>
public sealed record MockScheduleSeed(
    int Index,
    DateTimeOffset Departure,
    DateTimeOffset Arrival,
    decimal EconomyBaseFare);

/// <summary>
/// Produces a deterministic set of flights for a search (same criteria => same flights), seeded
/// per provider. Stands in for the real airline schedules a live API would return.
/// </summary>
public static class MockScheduleGenerator
{
    private static readonly TimeSpan[] DepartureSlots =
    [
        TimeSpan.FromHours(6.5), TimeSpan.FromHours(9), TimeSpan.FromHours(13.25),
        TimeSpan.FromHours(17), TimeSpan.FromHours(21.5)
    ];

    public static IReadOnlyList<MockScheduleSeed> Generate(
        string providerKey,
        Route route,
        DateOnly departureDate,
        CabinClass cabin,
        decimal baseFareBias)
    {
        var seed = $"{providerKey}|{route.Origin.Code}|{route.Destination.Code}|{departureDate:yyyyMMdd}|{cabin}"
            .GetDeterministicHash();
        var rng = new Random(seed);

        var flightCount = rng.Next(3, 6); // 3-5 flights
        var economyBase = EconomyBaseFare(route, baseFareBias, rng);
        var blockHours = BlockHours(route, rng);
        var slots = DepartureSlots.OrderBy(_ => rng.Next()).Take(flightCount).OrderBy(s => s).ToList();

        var seeds = new List<MockScheduleSeed>(flightCount);
        for (var i = 0; i < flightCount; i++)
        {
            var departure = new DateTimeOffset(
                departureDate.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero) + slots[i];
            var duration = blockHours + TimeSpan.FromMinutes(rng.Next(-25, 35));
            seeds.Add(new MockScheduleSeed(100 + i + (seed % 800), departure, departure + duration, economyBase));
        }

        return seeds;
    }

    private static decimal EconomyBaseFare(Route route, decimal bias, Random rng)
    {
        var distanceFactor = Math.Abs((route.Origin.Code + route.Destination.Code).GetDeterministicHash() % 320);
        var jitter = rng.Next(-15, 25);
        return Math.Max(49m, 80m + distanceFactor + bias + jitter);
    }

    private static TimeSpan BlockHours(Route route, Random rng)
    {
        var baseHours = route.IsInternational ? rng.Next(6, 11) : rng.Next(1, 5);
        return TimeSpan.FromHours(baseHours);
    }
}

internal static class DeterministicHashExtensions
{
    /// <summary>Stable hash independent of the runtime's randomized string hashing, so mock results are reproducible.</summary>
    public static int GetDeterministicHash(this string value)
    {
        unchecked
        {
            var hash = 23;
            foreach (var c in value)
                hash = hash * 31 + c;
            return hash & 0x7FFFFFFF;
        }
    }
}
