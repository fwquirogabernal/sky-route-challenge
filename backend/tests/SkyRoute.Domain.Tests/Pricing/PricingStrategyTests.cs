using FluentAssertions;
using SkyRoute.Domain.Common;
using SkyRoute.Domain.Pricing;
using Xunit;

namespace SkyRoute.Domain.Tests.Pricing;

public class PricingStrategyTests
{
    private readonly GlobalAirPricingStrategy _globalAir = new();
    private readonly BudgetWingsPricingStrategy _budgetWings = new();

    [Theory]
    [InlineData(100, 115.00)]   // +15% fuel surcharge
    [InlineData(200.50, 230.58)] // rounds to 2dp away-from-zero
    [InlineData(0, 0)]
    public void GlobalAir_adds_15pct_fuel_surcharge_rounded_to_2dp(decimal baseFare, decimal expected)
    {
        var result = _globalAir.CalculateFinalFare(new Money(baseFare));

        result.Amount.Should().Be(expected);
        result.Currency.Should().Be("USD");
    }

    [Theory]
    [InlineData(100, 90.00)]    // -10% discount
    [InlineData(50, 45.00)]
    public void BudgetWings_applies_10pct_discount(decimal baseFare, decimal expected)
    {
        _budgetWings.CalculateFinalFare(new Money(baseFare)).Amount.Should().Be(expected);
    }

    [Theory]
    [InlineData(33)]   // 33 - 10% = 29.70 -> floored to 29.99
    [InlineData(20)]   // well below floor
    [InlineData(0)]
    public void BudgetWings_never_returns_less_than_the_floor(decimal baseFare)
    {
        _budgetWings.CalculateFinalFare(new Money(baseFare)).Amount.Should().Be(29.99m);
    }

    [Fact]
    public void BudgetWings_floor_boundary_is_inclusive()
    {
        // 33.33 - 10% = 29.997 -> rounds to 30.00, just above the floor
        _budgetWings.CalculateFinalFare(new Money(33.33m)).Amount.Should().Be(30.00m);
    }
}
