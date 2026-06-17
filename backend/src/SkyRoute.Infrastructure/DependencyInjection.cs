using Microsoft.Extensions.DependencyInjection;
using SkyRoute.Application.Abstractions;
using SkyRoute.Infrastructure.Bookings;

namespace SkyRoute.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers internal infrastructure (persistence). External airline communication lives in
    /// the SkyRoute.Integration layer (see AddIntegration), not here.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IBookingRepository, InMemoryBookingRepository>();

        return services;
    }
}
