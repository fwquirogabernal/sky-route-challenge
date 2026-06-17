using MediatR;
using SkyRoute.Api.Contracts;
using SkyRoute.Application.Abstractions;

namespace SkyRoute.Api.Endpoints;

public static class BookingEndpoints
{
    public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/bookings").WithTags("Bookings");

        group.MapPost("/", async (
                CreateBookingRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(request.ToCommand(), cancellationToken);
                return Results.Created($"/api/bookings/{result.Reference}", result.ToResponse());
            })
            .WithName("CreateBooking")
            .WithSummary("Confirm a booking for a selected flight and return a booking reference.");

        group.MapGet("/{reference}", async (
                string reference,
                IBookingRepository bookings,
                CancellationToken cancellationToken) =>
            {
                var booking = await bookings.GetByReferenceAsync(reference, cancellationToken);
                return booking is null
                    ? Results.NotFound()
                    : Results.Ok(new CreateBookingResponse(
                        booking.Reference.Value,
                        new MoneyResponse(booking.TotalPrice.Amount, booking.TotalPrice.Currency),
                        booking.Passengers.Count));
            })
            .WithName("GetBooking")
            .WithSummary("Retrieve a booking by its reference.");

        return app;
    }
}
