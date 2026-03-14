using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using GroupBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GroupBooking.Infrastructure.Repositories;

public class GroupBookingRepository : GenericRepository<GroupBookingEntity>, IGroupBookingRepository
{
    public GroupBookingRepository(ApplicationDbContext context) : base(context) { }

    public async Task<GroupBookingEntity?> GetWithPassengersAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(g => g.Passengers)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }
}
