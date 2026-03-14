using GroupBooking.Domain.Entities;

namespace GroupBooking.Domain.Interfaces;

public interface IGroupBookingRepository : IGenericRepository<GroupBookingEntity>
{
    Task<GroupBookingEntity?> GetWithPassengersAsync(Guid id, CancellationToken cancellationToken = default);
}
