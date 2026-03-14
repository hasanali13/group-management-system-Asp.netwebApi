using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using GroupBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GroupBooking.Infrastructure.Repositories;

public class BookingRepository : GenericRepository<Booking>, IBookingRepository
{
    public BookingRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Booking?> GetByVoucherNoAsync(string voucherNo, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(b => b.VoucherNo == voucherNo, cancellationToken);
    }
}
