using GroupBooking.Domain.Common;
using GroupBooking.Domain.Entities;

namespace GroupBooking.Domain.Interfaces;

public interface IPassengerRepository : IGenericRepository<Passenger>
{
    Task<PagedResult<Passenger>> GetByGroupBookingIdAsync(Guid groupBookingId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
