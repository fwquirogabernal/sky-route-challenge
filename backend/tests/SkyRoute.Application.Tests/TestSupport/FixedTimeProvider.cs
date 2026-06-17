namespace SkyRoute.Application.Tests.TestSupport;

/// <summary>Minimal TimeProvider returning a fixed instant, to keep date-based validation deterministic.</summary>
public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
