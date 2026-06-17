using Microsoft.Extensions.DependencyInjection;
using SkyRoute.Application.Abstractions;
using SkyRoute.Integration.BudgetWings;
using SkyRoute.Integration.GlobalAir;

namespace SkyRoute.Integration;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the external airline integrations against the <see cref="IFlightProvider"/> port.
    /// Adding a future provider = a new folder + one block here; search aggregation picks it up.
    /// Mock clients are registered now; swap them for HttpClient-backed ones (AddHttpClient) to go live.
    /// </summary>
    public static IServiceCollection AddIntegration(this IServiceCollection services)
    {
        // GlobalAir
        services.AddSingleton<IGlobalAirClient, MockGlobalAirClient>();
        services.AddSingleton<IFlightProvider, GlobalAirProvider>();

        // BudgetWings
        services.AddSingleton<IBudgetWingsClient, MockBudgetWingsClient>();
        services.AddSingleton<IFlightProvider, BudgetWingsProvider>();

        return services;
    }
}
