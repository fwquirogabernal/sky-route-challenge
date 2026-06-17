using FluentAssertions;
using NSubstitute;
using SkyRoute.Application.Abstractions;
using SkyRoute.Application.Flights;
using SkyRoute.Application.Flights.SearchFlights;
using SkyRoute.Domain.Common;
using SkyRoute.Domain.Flights;
using Xunit;

namespace SkyRoute.Application.Tests.Flights;

public class SearchFlightsHandlerTests
{
    private static IFlightProvider ProviderReturning(string name, params FlightOffer[] offers)
    {
        var provider = Substitute.For<IFlightProvider>();
        provider.Name.Returns(name);
        provider.SearchAsync(Arg.Any<FlightSearchCriteria>(), Arg.Any<CancellationToken>())
            .Returns(offers);
        return provider;
    }

    private static FlightOffer Offer(string provider, string flightNumber) => new()
    {
        Id = $"{provider}:{flightNumber}",
        Provider = provider,
        FlightNumber = flightNumber,
        Route = Route.FromCodes("JFK", "LHR")!,
        DepartureTime = DateTimeOffset.Parse("2030-01-01T09:00:00Z"),
        ArrivalTime = DateTimeOffset.Parse("2030-01-01T16:00:00Z"),
        CabinClass = CabinClass.Economy,
        PassengerCount = 1,
        PricePerPassenger = new Money(100m),
    };

    [Fact]
    public async Task Merges_offers_from_all_providers()
    {
        var handler = new SearchFlightsHandler(new[]
        {
            ProviderReturning("GlobalAir", Offer("GlobalAir", "GA101")),
            ProviderReturning("BudgetWings", Offer("BudgetWings", "BW201"), Offer("BudgetWings", "BW202")),
        });

        var result = await handler.Handle(
            new SearchFlightsQuery("JFK", "LHR", new DateOnly(2030, 1, 1), 1, CabinClass.Economy),
            CancellationToken.None);

        result.Offers.Should().HaveCount(3);
        result.Offers.Select(o => o.Provider).Should().Contain(new[] { "GlobalAir", "BudgetWings" });
    }

    [Fact]
    public async Task Surfaces_international_flag_and_required_document()
    {
        var handler = new SearchFlightsHandler(new[] { ProviderReturning("GlobalAir") });

        var result = await handler.Handle(
            new SearchFlightsQuery("JFK", "LHR", new DateOnly(2030, 1, 1), 1, CabinClass.Economy),
            CancellationToken.None);

        result.IsInternational.Should().BeTrue();
        result.RequiredDocument.Should().Be(TravelDocumentType.Passport);
    }
}
