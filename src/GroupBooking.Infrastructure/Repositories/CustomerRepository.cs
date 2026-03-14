using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using GroupBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GroupBooking.Infrastructure.Repositories;

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Customer?> GetByPassportNumberAsync(string passportNumber, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.PassportNumber == passportNumber, cancellationToken);
    }
}
