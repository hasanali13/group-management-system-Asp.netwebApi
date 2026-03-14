using GroupBooking.Domain.Entities;

namespace GroupBooking.Domain.Interfaces;

public interface IBookingRepository : IGenericRepository<Booking>
{
    Task<Booking?> GetByVoucherNoAsync(string voucherNo, CancellationToken cancellationToken = default);
}
