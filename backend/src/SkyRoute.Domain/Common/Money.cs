namespace SkyRoute.Domain.Common;

/// <summary>
/// Value object for money. Always uses <see cref="decimal"/> (never double) so currency
/// arithmetic and rounding behave correctly. Immutable.
/// </summary>
public readonly record struct Money(decimal Amount, string Currency = "USD")
{
    public static Money Zero(string currency = "USD") => new(0m, currency);

    public Money RoundTo(int decimals) =>
        this with { Amount = Math.Round(Amount, decimals, MidpointRounding.AwayFromZero) };

    public static Money operator *(Money money, int factor) =>
        money with { Amount = money.Amount * factor };

    public static bool operator >(Money a, Money b) => Compare(a, b) > 0;
    public static bool operator <(Money a, Money b) => Compare(a, b) < 0;
    public static bool operator >=(Money a, Money b) => Compare(a, b) >= 0;
    public static bool operator <=(Money a, Money b) => Compare(a, b) <= 0;

    private static int Compare(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException(
                $"Cannot compare money in different currencies: {a.Currency} vs {b.Currency}.");
        return a.Amount.CompareTo(b.Amount);
    }

    public override string ToString() => $"{Currency} {Amount:0.00}";
}
