using SkyRoute.Application.Bookings.CreateBooking;
using SkyRoute.Application.Flights.SearchFlights;
using SkyRoute.Domain.Common;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Api.Contracts;

public static class ContractMapping
{
    public static SearchFlightsQuery ToQuery(this SearchFlightsRequest request) =>
        new(request.Origin, request.Destination, request.DepartureDate, request.Passengers, request.Cabin);

    public static SearchFlightsResponse ToResponse(this SearchFlightsResult result) =>
        new(
            result.Offers.Select(ToResponse).ToList(),
            result.IsInternational,
            result.RequiredDocument);

    public static FlightOfferResponse ToResponse(this FlightOffer offer) =>
        new(
            offer.Id,
            offer.Provider,
            offer.FlightNumber,
            offer.Route.Origin.Code,
            offer.Route.Destination.Code,
            offer.DepartureTime,
            offer.ArrivalTime,
            (int)offer.Duration.TotalMinutes,
            offer.CabinClass,
            offer.PassengerCount,
            offer.PricePerPassenger.ToResponse(),
            offer.TotalPrice.ToResponse());

    public static MoneyResponse ToResponse(this Money money) => new(money.Amount, money.Currency);

    public static CreateBookingCommand ToCommand(this CreateBookingRequest request) =>
        new(
            request.Origin,
            request.Destination,
            request.Provider,
            request.FlightNumber,
            request.DepartureTime,
            request.ArrivalTime,
            request.Cabin,
            request.Passengers,
            request.PricePerPassenger,
            request.PassengerDetails.Select(p => new PassengerDetails(p.FullName, p.Email, p.DocumentNumber)).ToList());

    public static CreateBookingResponse ToResponse(this CreateBookingResult result) =>
        new(result.Reference, new MoneyResponse(result.TotalPrice, result.Currency), result.Passengers);
}
