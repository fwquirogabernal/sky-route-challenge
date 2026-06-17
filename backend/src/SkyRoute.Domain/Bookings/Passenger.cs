namespace SkyRoute.Domain.Bookings;

/// <summary>A passenger on a booking. The document is interpreted per the journey's required type.</summary>
public sealed record Passenger(string FullName, string Email, string DocumentNumber);
