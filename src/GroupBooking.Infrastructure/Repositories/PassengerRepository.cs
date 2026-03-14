using GroupBooking.Domain.Common;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using GroupBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GroupBooking.Infrastructure.Repositories;

public class PassengerRepository : GenericRepository<Passenger>, IPassengerRepository
{
    public PassengerRepository(ApplicationDbContext context) : base(context) { }

    public async Task<PagedResult<Passenger>> GetByGroupBookingIdAsync(
        Guid groupBookingId, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(p => p.GroupBookingId == groupBookingId);

        var totalRecords = await query.CountAsync(cancellationToken);

        var data = await query
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Passenger>
        {
            Data = data,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords
        };
    }
}
