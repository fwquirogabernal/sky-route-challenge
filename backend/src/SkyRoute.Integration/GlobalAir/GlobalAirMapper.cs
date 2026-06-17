using SkyRoute.Domain.Common;
using SkyRoute.Domain.Flights;
using SkyRoute.Domain.Pricing;

namespace SkyRoute.Integration.GlobalAir;

/// <summary>
/// Anti-corruption mapping: GlobalAir wire DTO -> our <see cref="FlightOffer"/>, applying the
/// GlobalAir pricing rule to the base fare. GlobalAir's vocabulary stops here.
/// </summary>
internal static class GlobalAirMapper
{
    private static readonly IPricingStrategy Pricing = new GlobalAirPricingStrategy();

    public static FlightOffer ToOffer(GlobalAirFlightDto dto, Route route, int passengers)
    {
        var perPassenger = Pricing.CalculateFinalFare(new Money(dto.BaseFareUsd));

        return new FlightOffer
        {
            Id = $"GlobalAir:{dto.FlightCode}",
            Provider = "GlobalAir",
            FlightNumber = dto.FlightCode,
            Route = route,
            DepartureTime = DateTimeOffset.Parse(dto.DepartureUtc, null, System.Globalization.DateTimeStyles.RoundtripKind),
            ArrivalTime = DateTimeOffset.Parse(dto.ArrivalUtc, null, System.Globalization.DateTimeStyles.RoundtripKind),
            CabinClass = GlobalAirCabin.ToCabin(dto.CabinName),
            PassengerCount = passengers,
            PricePerPassenger = perPassenger,
        };
    }
}
