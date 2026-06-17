using System.Text.RegularExpressions;
using FluentValidation;
using SkyRoute.Domain.Airports;
using SkyRoute.Domain.Flights;

namespace SkyRoute.Application.Bookings.CreateBooking;

/// <summary>
/// Validates a booking. The document rule is route-dependent: international journeys require a
/// Passport number, domestic journeys a National ID, each with its own format — mirroring the
/// label/validation switch the UI performs.
/// </summary>
public sealed partial class CreateBookingValidator : AbstractValidator<CreateBookingCommand>
{
    // Passport: 6-9 alphanumeric. National ID: 5-12 alphanumeric. (Simplified for the challenge.)
    [GeneratedRegex("^[A-Za-z0-9]{6,9}$")]
    private static partial Regex PassportRegex();

    [GeneratedRegex("^[A-Za-z0-9]{5,12}$")]
    private static partial Regex NationalIdRegex();

    public CreateBookingValidator()
    {
        RuleFor(x => x.OriginCode).NotEmpty().Must(AirportCatalog.Exists).WithMessage("Unknown origin airport.");
        RuleFor(x => x.DestinationCode).NotEmpty().Must(AirportCatalog.Exists).WithMessage("Unknown destination airport.");
        RuleFor(x => x.Provider).NotEmpty();
        RuleFor(x => x.FlightNumber).NotEmpty();
        RuleFor(x => x.Cabin).IsInEnum();

        RuleFor(x => x.PricePerPassenger).GreaterThan(0m);
        RuleFor(x => x.Passengers).InclusiveBetween(1, 9);

        RuleFor(x => x.ArrivalTime)
            .GreaterThan(x => x.DepartureTime)
            .WithMessage("Arrival must be after departure.");

        RuleFor(x => x.PassengerDetails)
            .NotEmpty().WithMessage("At least one passenger is required.")
            .Must((cmd, list) => list.Count == cmd.Passengers)
            .WithMessage("Number of passenger detail entries must match the passenger count.");

        RuleForEach(x => x.PassengerDetails).SetValidator(cmd => new PassengerDetailsValidator(RequiredDocument(cmd)));
    }

    private static TravelDocumentType RequiredDocument(CreateBookingCommand cmd) =>
        Route.FromCodes(cmd.OriginCode, cmd.DestinationCode)?.RequiredDocument ?? TravelDocumentType.NationalId;

    private sealed class PassengerDetailsValidator : AbstractValidator<PassengerDetails>
    {
        public PassengerDetailsValidator(TravelDocumentType requiredDocument)
        {
            RuleFor(p => p.FullName).NotEmpty().MaximumLength(120);
            RuleFor(p => p.Email).NotEmpty().EmailAddress();

            if (requiredDocument == TravelDocumentType.Passport)
            {
                RuleFor(p => p.DocumentNumber)
                    .Must(d => PassportRegex().IsMatch(d ?? string.Empty))
                    .WithMessage("Passport number must be 6-9 alphanumeric characters.");
            }
            else
            {
                RuleFor(p => p.DocumentNumber)
                    .Must(d => NationalIdRegex().IsMatch(d ?? string.Empty))
                    .WithMessage("National ID must be 5-12 alphanumeric characters.");
            }
        }
    }
}
