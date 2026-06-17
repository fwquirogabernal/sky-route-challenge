using SkyRoute.Domain.Bookings;

namespace SkyRoute.Application.Abstractions;

/// <summary>Persistence port for bookings. Backed by an in-memory store for this challenge.</summary>
public interface IBookingRepository
{
    Task AddAsync(Booking booking, CancellationToken cancellationToken);

    Task<Booking?> GetByReferenceAsync(string reference, CancellationToken cancellationToken);
}
