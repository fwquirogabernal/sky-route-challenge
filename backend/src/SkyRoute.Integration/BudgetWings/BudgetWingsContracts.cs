namespace SkyRoute.Integration.BudgetWings;

/// <summary>
/// External BudgetWings API shapes — intentionally unlike GlobalAir's: epoch-seconds departure,
/// duration in minutes, numeric cabin codes, pre-discount fare. Confined to this folder.
/// </summary>
public sealed record BudgetWingsSearchRequest(
    string From,
    string To,
    string Date,
    int CabinCode);

public sealed record BudgetWingsFareDto(
    string Code,
    string From,
    string To,
    long DepartEpochSeconds,
    int DurationMinutes,
    int CabinCode,
    decimal FareBeforeDiscount);
