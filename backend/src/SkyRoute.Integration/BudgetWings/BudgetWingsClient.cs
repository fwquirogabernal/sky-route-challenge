using SkyRoute.Domain.Flights;
using SkyRoute.Integration.Abstractions;

namespace SkyRoute.Integration.BudgetWings;

/// <summary>Transport to BudgetWings. A real implementation would issue an HTTP call here.</summary>
public interface IBudgetWingsClient
{
    Task<IReadOnlyList<BudgetWingsFareDto>> SearchAsync(BudgetWingsSearchRequest request, CancellationToken cancellationToken);
}

/// <summary>Mock BudgetWings transport: produces the airline's wire-format DTOs deterministically.</summary>
public sealed class MockBudgetWingsClient : IBudgetWingsClient
{
    private const string ProviderKey = "BudgetWings";
    private const decimal BaseFareBias = 0m; // low-cost carrier
    private const string FlightPrefix = "BW";

    public Task<IReadOnlyList<BudgetWingsFareDto>> SearchAsync(BudgetWingsSearchRequest request, CancellationToken cancellationToken)
    {
        var route = Route.FromCodes(request.From, request.To)
            ?? throw new InvalidOperationException($"BudgetWings: unknown route {request.From}->{request.To}.");
        var date = DateOnly.ParseExact(request.Date, "yyyy-MM-dd");
        var cabin = BudgetWingsCabin.ToCabin(request.CabinCode);

        var seeds = MockScheduleGenerator.Generate(ProviderKey, route, date, cabin, BaseFareBias);
        var cabinMultiplier = CabinFare.Multiplier(cabin);

        var dtos = seeds.Select(s => new BudgetWingsFareDto(
            Code: $"{FlightPrefix}{s.Index}",
            From: request.From,
            To: request.To,
            DepartEpochSeconds: s.Departure.ToUnixTimeSeconds(),
            DurationMinutes: (int)(s.Arrival - s.Departure).TotalMinutes,
            CabinCode: request.CabinCode,
            FareBeforeDiscount: Math.Round(s.EconomyBaseFare * cabinMultiplier, 2))).ToList();

        return Task.FromResult<IReadOnlyList<BudgetWingsFareDto>>(dtos);
    }
}
