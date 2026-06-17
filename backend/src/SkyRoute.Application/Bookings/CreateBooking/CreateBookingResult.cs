namespace SkyRoute.Application.Bookings.CreateBooking;

public sealed record CreateBookingResult(
    string Reference,
    decimal TotalPrice,
    string Currency,
    int Passengers);
