using FluentValidation;
using SkyRoute.Domain.Airports;

namespace SkyRoute.Application.Flights.SearchFlights;

public sealed class SearchFlightsValidator : AbstractValidator<SearchFlightsQuery>
{
    public SearchFlightsValidator(TimeProvider timeProvider)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        RuleFor(x => x.OriginCode)
            .NotEmpty().WithMessage("Origin airport is required.")
            .Must(AirportCatalog.Exists).WithMessage("Unknown origin airport.");

        RuleFor(x => x.DestinationCode)
            .NotEmpty().WithMessage("Destination airport is required.")
            .Must(AirportCatalog.Exists).WithMessage("Unknown destination airport.");

        RuleFor(x => x)
            .Must(x => !string.Equals(x.OriginCode, x.DestinationCode, StringComparison.OrdinalIgnoreCase))
            .WithMessage("Origin and destination must be different.")
            .WithName("DestinationCode");

        RuleFor(x => x.DepartureDate)
            .GreaterThanOrEqualTo(today).WithMessage("Departure date cannot be in the past.");

        RuleFor(x => x.Passengers)
            .InclusiveBetween(1, 9).WithMessage("Passengers must be between 1 and 9.");

        RuleFor(x => x.Cabin)
            .IsInEnum().WithMessage("Invalid cabin class.");
    }
}
