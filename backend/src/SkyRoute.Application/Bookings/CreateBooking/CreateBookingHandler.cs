using MediatR;
using SkyRoute.Application.Abstractions;
using SkyRoute.Domain.Bookings;
using SkyRoute.Domain.Common;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Application.Bookings.CreateBooking;

public sealed class CreateBookingHandler : IRequestHandler<CreateBookingCommand, CreateBookingResult>
{
    private readonly IBookingRepository _bookings;
    private readonly TimeProvider _timeProvider;

    public CreateBookingHandler(IBookingRepository bookings, TimeProvider timeProvider)
    {
        _bookings = bookings;
        _timeProvider = timeProvider;
    }

    public async Task<CreateBookingResult> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var route = Route.FromCodes(request.OriginCode, request.DestinationCode)
            ?? throw new InvalidOperationException(
                $"Route {request.OriginCode}->{request.DestinationCode} could not be resolved.");

        var offer = new FlightOffer
        {
            Id = $"{request.Provider}-{request.FlightNumber}",
            Provider = request.Provider,
            FlightNumber = request.FlightNumber,
            Route = route,
            DepartureTime = request.DepartureTime,
            ArrivalTime = request.ArrivalTime,
            CabinClass = request.Cabin,
            PassengerCount = request.Passengers,
            PricePerPassenger = new Money(request.PricePerPassenger),
        };

        var passengers = request.PassengerDetails
            .Select(p => new Passenger(p.FullName, p.Email, p.DocumentNumber))
            .ToList();

        var booking = Booking.Create(offer, passengers, _timeProvider.GetUtcNow());
        await _bookings.AddAsync(booking, cancellationToken);

        return new CreateBookingResult(
            booking.Reference.Value,
            booking.TotalPrice.Amount,
            booking.TotalPrice.Currency,
            passengers.Count);
    }
}
