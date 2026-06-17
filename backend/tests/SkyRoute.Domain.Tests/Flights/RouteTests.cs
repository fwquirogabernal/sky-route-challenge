using FluentAssertions;
using SkyRoute.Domain.Flights;
using Xunit;

namespace SkyRoute.Domain.Tests.Flights;

public class RouteTests
{
    [Fact]
    public void Different_countries_is_international_and_requires_passport()
    {
        var route = Route.FromCodes("JFK", "LHR")!; // US -> GB

        route.IsInternational.Should().BeTrue();
        route.RequiredDocument.Should().Be(TravelDocumentType.Passport);
    }

    [Fact]
    public void Same_country_is_domestic_and_requires_national_id()
    {
        var route = Route.FromCodes("JFK", "LAX")!; // US -> US

        route.IsInternational.Should().BeFalse();
        route.RequiredDocument.Should().Be(TravelDocumentType.NationalId);
    }

    [Theory]
    [InlineData("JFK", "JFK")] // same airport
    [InlineData("JFK", "ZZZ")] // unknown destination
    [InlineData("???", "LHR")] // unknown origin
    public void Invalid_code_pairs_resolve_to_null(string origin, string destination)
    {
        Route.FromCodes(origin, destination).Should().BeNull();
    }
}
