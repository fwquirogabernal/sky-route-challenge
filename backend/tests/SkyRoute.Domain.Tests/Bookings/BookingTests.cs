using FluentAssertions;
using SkyRoute.Domain.Bookings;
using SkyRoute.Domain.Common;
using SkyRoute.Domain.Flights;
using Xunit;

namespace SkyRoute.Domain.Tests.Bookings;

public class BookingTests
{
    private static FlightOffer OfferFor(int passengers) => new()
    {
        Id = "GlobalAir:GA101",
        Provider = "GlobalAir",
        FlightNumber = "GA101",
        Route = Route.FromCodes("JFK", "LHR")!,
        DepartureTime = DateTimeOffset.Parse("2030-01-01T09:00:00Z"),
        ArrivalTime = DateTimeOffset.Parse("2030-01-01T16:00:00Z"),
        CabinClass = CabinClass.Economy,
        PassengerCount = passengers,
        PricePerPassenger = new Money(100m),
    };

    private static Passenger SomePassenger(int i) => new($"Pax {i}", $"pax{i}@mail.com", "AB123456");

    [Fact]
    public void Create_sets_total_from_offer_and_generates_reference()
    {
        var offer = OfferFor(2);
        var passengers = new[] { SomePassenger(1), SomePassenger(2) };

        var booking = Booking.Create(offer, passengers, DateTimeOffset.UnixEpoch);

        booking.TotalPrice.Amount.Should().Be(200m); // 100 * 2
        booking.Reference.Value.Should().StartWith("SR-").And.HaveLength(9);
    }

    [Fact]
    public void Create_rejects_passenger_count_mismatch()
    {
        var offer = OfferFor(2);
        var act = () => Booking.Create(offer, new[] { SomePassenger(1) }, DateTimeOffset.UnixEpoch);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_rejects_empty_passenger_list()
    {
        var offer = OfferFor(1);
        var act = () => Booking.Create(offer, Array.Empty<Passenger>(), DateTimeOffset.UnixEpoch);

        act.Should().Throw<ArgumentException>();
    }
}
