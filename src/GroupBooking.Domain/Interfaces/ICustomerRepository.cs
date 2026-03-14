using GroupBooking.Domain.Entities;

namespace GroupBooking.Domain.Interfaces;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<Customer?> GetByPassportNumberAsync(string passportNumber, CancellationToken cancellationToken = default);
}
