using System.Collections.Concurrent;
using SkyRoute.Application.Abstractions;
using SkyRoute.Domain.Bookings;

namespace SkyRoute.Infrastructure.Bookings;

/// <summary>
/// In-memory booking store. Registered as a singleton; bookings live for the process lifetime
/// only. A real implementation would swap this for a database without touching callers.
/// </summary>
public sealed class InMemoryBookingRepository : IBookingRepository
{
    private readonly ConcurrentDictionary<string, Booking> _bookings = new(StringComparer.OrdinalIgnoreCase);

    public Task AddAsync(Booking booking, CancellationToken cancellationToken)
    {
        _bookings[booking.Reference.Value] = booking;
        return Task.CompletedTask;
    }

    public Task<Booking?> GetByReferenceAsync(string reference, CancellationToken cancellationToken)
    {
        _bookings.TryGetValue(reference, out var booking);
        return Task.FromResult(booking);
    }
}
