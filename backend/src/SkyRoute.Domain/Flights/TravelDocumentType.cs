namespace SkyRoute.Domain.Flights;

/// <summary>
/// Travel document required for a journey. International journeys require a passport;
/// domestic journeys require a national identity document.
/// </summary>
public enum TravelDocumentType
{
    NationalId = 0,
    Passport = 1
}
