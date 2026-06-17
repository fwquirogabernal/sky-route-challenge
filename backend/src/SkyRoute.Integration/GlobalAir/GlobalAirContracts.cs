namespace SkyRoute.Integration.GlobalAir;

/// <summary>
/// External GlobalAir API shapes (their wire format, not ours). ISO-8601 time strings and a
/// textual cabin name. Confined to this folder — never leaks past the mapper.
/// </summary>
public sealed record GlobalAirSearchRequest(
    string Origin,
    string Destination,
    string DepartureDate,
    string CabinName);

public sealed record GlobalAirFlightDto(
    string FlightCode,
    string OriginIata,
    string DestinationIata,
    string DepartureUtc,
    string ArrivalUtc,
    string CabinName,
    decimal BaseFareUsd);
