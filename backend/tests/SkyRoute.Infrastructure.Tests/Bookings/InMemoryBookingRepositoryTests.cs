using FluentAssertions;
using SkyRoute.Domain.Bookings;
using SkyRoute.Domain.Common;
using SkyRoute.Domain.Flights;
using SkyRoute.Infrastructure.Bookings;
using Xunit;

namespace SkyRoute.Infrastructure.Tests.Bookings;

public class InMemoryBookingRepositoryTests
{
    private static Booking SampleBooking()
    {
        var offer = new FlightOffer
        {
            Id = "GlobalAir:GA101",
            Provider = "GlobalAir",
            FlightNumber = "GA101",
            Route = Route.FromCodes("JFK", "LHR")!,
            DepartureTime = DateTimeOffset.Parse("2030-01-01T09:00:00Z"),
            ArrivalTime = DateTimeOffset.Parse("2030-01-01T16:00:00Z"),
            CabinClass = CabinClass.Economy,
            PassengerCount = 1,
            PricePerPassenger = new Money(115m),
        };
        return Booking.Create(offer, new[] { new Passenger("Ada", "ada@mail.com", "AB123456") }, DateTimeOffset.UnixEpoch);
    }

    [Fact]
    public async Task Stored_booking_can_be_retrieved_by_reference()
    {
        var repo = new InMemoryBookingRepository();
        var booking = SampleBooking();

        await repo.AddAsync(booking, CancellationToken.None);
        var found = await repo.GetByReferenceAsync(booking.Reference.Value, CancellationToken.None);

        found.Should().NotBeNull();
        found!.Reference.Should().Be(booking.Reference);
    }

    [Fact]
    public async Task Unknown_reference_returns_null()
    {
        var repo = new InMemoryBookingRepository();

        var found = await repo.GetByReferenceAsync("SR-NOPE12", CancellationToken.None);

        found.Should().BeNull();
    }
}
