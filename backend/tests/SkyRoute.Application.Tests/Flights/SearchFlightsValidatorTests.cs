using FluentValidation.TestHelper;
using SkyRoute.Application.Flights.SearchFlights;
using SkyRoute.Application.Tests.TestSupport;
using SkyRoute.Domain.Flights;
using Xunit;

namespace SkyRoute.Application.Tests.Flights;

public class SearchFlightsValidatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 16);
    private readonly SearchFlightsValidator _validator =
        new(new FixedTimeProvider(new DateTimeOffset(2026, 6, 16, 12, 0, 0, TimeSpan.Zero)));

    private static SearchFlightsQuery Valid() =>
        new("JFK", "LHR", Today.AddDays(3), 2, CabinClass.Economy);

    [Fact]
    public void Valid_query_passes()
    {
        _validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Unknown_origin_fails()
    {
        _validator.TestValidate(Valid() with { OriginCode = "ZZZ" })
            .ShouldHaveValidationErrorFor(x => x.OriginCode);
    }

    [Fact]
    public void Same_origin_and_destination_fails()
    {
        _validator.TestValidate(Valid() with { DestinationCode = "JFK" })
            .ShouldHaveValidationErrorFor(x => x.DestinationCode);
    }

    [Fact]
    public void Past_departure_date_fails()
    {
        _validator.TestValidate(Valid() with { DepartureDate = Today.AddDays(-1) })
            .ShouldHaveValidationErrorFor(x => x.DepartureDate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void Passenger_count_out_of_range_fails(int passengers)
    {
        _validator.TestValidate(Valid() with { Passengers = passengers })
            .ShouldHaveValidationErrorFor(x => x.Passengers);
    }
}
