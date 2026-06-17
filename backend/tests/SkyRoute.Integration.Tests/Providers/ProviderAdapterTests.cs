using FluentAssertions;
using SkyRoute.Application.Abstractions;
using SkyRoute.Application.Flights;
using SkyRoute.Domain.Flights;
using SkyRoute.Integration.BudgetWings;
using SkyRoute.Integration.GlobalAir;
using Xunit;

namespace SkyRoute.Integration.Tests.Providers;

public class ProviderAdapterTests
{
    private static FlightSearchCriteria Criteria(CabinClass cabin = CabinClass.Economy, int passengers = 2) =>
        new(Route.FromCodes("JFK", "LHR")!, new DateOnly(2030, 5, 20), passengers, cabin);

    public static IEnumerable<object[]> Providers =>
        new[]
        {
            new object[] { (IFlightProvider)new GlobalAirProvider(new MockGlobalAirClient()) },
            new object[] { (IFlightProvider)new BudgetWingsProvider(new MockBudgetWingsClient()) },
        };

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task Maps_external_response_to_offers_matching_criteria(IFlightProvider provider)
    {
        var criteria = Criteria(CabinClass.Business, passengers: 3);

        var offers = await provider.SearchAsync(criteria, CancellationToken.None);

        offers.Should().NotBeEmpty();
        offers.Should().OnlyContain(o =>
            o.Provider == provider.Name &&
            o.CabinClass == CabinClass.Business &&
            o.PassengerCount == 3 &&
            o.Route == criteria.Route);
        offers.Should().OnlyContain(o => o.DepartureTime.Date == criteria.DepartureDate.ToDateTime(TimeOnly.MinValue));
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task Prices_are_positive_and_total_is_per_passenger_times_count(IFlightProvider provider)
    {
        var offers = await provider.SearchAsync(Criteria(passengers: 4), CancellationToken.None);

        offers.Should().OnlyContain(o => o.PricePerPassenger.Amount > 0m);
        offers.Should().OnlyContain(o => o.TotalPrice.Amount == o.PricePerPassenger.Amount * 4);
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task Same_criteria_produce_identical_results(IFlightProvider provider)
    {
        var first = await provider.SearchAsync(Criteria(), CancellationToken.None);
        var second = await provider.SearchAsync(Criteria(), CancellationToken.None);

        second.Should().BeEquivalentTo(first);
    }

    [Fact]
    public async Task BudgetWings_respects_the_29_99_floor()
    {
        var provider = new BudgetWingsProvider(new MockBudgetWingsClient());

        var offers = await provider.SearchAsync(Criteria(), CancellationToken.None);

        offers.Should().OnlyContain(o => o.PricePerPassenger.Amount >= 29.99m);
    }

    [Fact]
    public async Task GlobalAir_applies_its_pricing_rule_to_the_wire_base_fare()
    {
        // Compare the mapped offer price against the raw DTO base fare to prove the ACL applies pricing.
        var client = new MockGlobalAirClient();
        var request = new GlobalAirSearchRequest("JFK", "LHR", "2030-05-20", "ECONOMY");
        var dtos = await client.SearchAsync(request, CancellationToken.None);

        var offers = await new GlobalAirProvider(client).SearchAsync(Criteria(passengers: 1), CancellationToken.None);

        // base + 15% fuel surcharge, rounded to 2dp
        var expected = Math.Round(dtos[0].BaseFareUsd * 1.15m, 2);
        offers[0].PricePerPassenger.Amount.Should().Be(expected);
    }
}
