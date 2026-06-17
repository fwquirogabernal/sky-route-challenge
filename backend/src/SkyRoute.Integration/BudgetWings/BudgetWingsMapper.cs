using SkyRoute.Domain.Common;
using SkyRoute.Domain.Flights;
using SkyRoute.Domain.Pricing;

namespace SkyRoute.Integration.BudgetWings;

/// <summary>
/// Anti-corruption mapping: BudgetWings wire DTO -> our <see cref="FlightOffer"/>, applying the
/// BudgetWings pricing rule (incl. the $29.99 floor) to the pre-discount fare.
/// </summary>
internal static class BudgetWingsMapper
{
    private static readonly IPricingStrategy Pricing = new BudgetWingsPricingStrategy();

    public static FlightOffer ToOffer(BudgetWingsFareDto dto, Route route, int passengers)
    {
        var perPassenger = Pricing.CalculateFinalFare(new Money(dto.FareBeforeDiscount));
        var departure = DateTimeOffset.FromUnixTimeSeconds(dto.DepartEpochSeconds);

        return new FlightOffer
        {
            Id = $"BudgetWings:{dto.Code}",
            Provider = "BudgetWings",
            FlightNumber = dto.Code,
            Route = route,
            DepartureTime = departure,
            ArrivalTime = departure.AddMinutes(dto.DurationMinutes),
            CabinClass = BudgetWingsCabin.ToCabin(dto.CabinCode),
            PassengerCount = passengers,
            PricePerPassenger = perPassenger,
        };
    }
}
