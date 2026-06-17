namespace SkyRoute.Domain.Airports;

/// <summary>
/// A bookable airport. <see cref="Country"/> drives domestic vs international classification,
/// which in turn decides the travel-document requirement (Passport vs National ID).
/// </summary>
public sealed record Airport(string Code, string Name, string City, string Country);
