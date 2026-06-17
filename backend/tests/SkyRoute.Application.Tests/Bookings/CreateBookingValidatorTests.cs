using FluentValidation.TestHelper;
using SkyRoute.Application.Bookings.CreateBooking;
using SkyRoute.Domain.Flights;
using Xunit;

namespace SkyRoute.Application.Tests.Bookings;

public class CreateBookingValidatorTests
{
    private readonly CreateBookingValidator _validator = new();

    private static CreateBookingCommand Command(string origin, string destination, string documentNumber) =>
        new(
            origin, destination, "GlobalAir", "GA101",
            DateTimeOffset.Parse("2030-01-01T09:00:00Z"),
            DateTimeOffset.Parse("2030-01-01T16:00:00Z"),
            CabinClass.Economy, 1, 115m,
            [new PassengerDetails("Ada Lovelace", "ada@mail.com", documentNumber)]);

    [Fact]
    public void International_route_accepts_passport_format()
    {
        // JFK (US) -> LHR (GB): passport = 6-9 alphanumeric
        _validator.TestValidate(Command("JFK", "LHR", "AB123456"))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void International_route_rejects_too_short_passport()
    {
        _validator.TestValidate(Command("JFK", "LHR", "AB12")) // 4 chars, below passport min
            .ShouldHaveValidationErrorFor("PassengerDetails[0].DocumentNumber");
    }

    [Fact]
    public void Domestic_route_accepts_national_id_format()
    {
        // JFK (US) -> LAX (US): national id = 5-12 alphanumeric
        _validator.TestValidate(Command("JFK", "LAX", "ID9876543210"))
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Passenger_detail_count_must_match_passenger_count()
    {
        var cmd = Command("JFK", "LHR", "AB123456") with { Passengers = 2 };
        _validator.TestValidate(cmd).ShouldHaveValidationErrorFor(x => x.PassengerDetails);
    }

    [Fact]
    public void Invalid_email_fails()
    {
        _validator.TestValidate(Command("JFK", "LHR", "AB123456") with
            {
                PassengerDetails = [new PassengerDetails("Ada", "not-an-email", "AB123456")]
            })
            .ShouldHaveValidationErrorFor("PassengerDetails[0].Email");
    }
}
