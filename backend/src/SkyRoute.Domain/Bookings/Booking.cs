using SkyRoute.Domain.Common;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Domain.Bookings;

/// <summary>
/// A confirmed booking for a selected flight. Captures a snapshot of the priced offer so the
/// booking stays accurate even if provider prices change later.
/// </summary>
public sealed class Booking
{
    public BookingReference Reference { get; }
    public FlightOffer Flight { get; }
    public IReadOnlyList<Passenger> Passengers { get; }
    public Money TotalPrice { get; }
    public DateTimeOffset CreatedAt { get; }

    private Booking(
        BookingReference reference,
        FlightOffer flight,
        IReadOnlyList<Passenger> passengers,
        Money totalPrice,
        DateTimeOffset createdAt)
    {
        Reference = reference;
        Flight = flight;
        Passengers = passengers;
        TotalPrice = totalPrice;
        CreatedAt = createdAt;
    }

    public static Booking Create(FlightOffer flight, IReadOnlyList<Passenger> passengers, DateTimeOffset createdAt)
    {
        ArgumentNullException.ThrowIfNull(flight);
        ArgumentNullException.ThrowIfNull(passengers);
        if (passengers.Count == 0)
            throw new ArgumentException("A booking requires at least one passenger.", nameof(passengers));
        if (passengers.Count != flight.PassengerCount)
            throw new ArgumentException(
                $"Passenger count ({passengers.Count}) does not match the searched flight ({flight.PassengerCount}).",
                nameof(passengers));

        return new Booking(BookingReference.New(), flight, passengers, flight.TotalPrice, createdAt);
    }
}
