using GroupBooking.Application.Common;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using MediatR;

namespace GroupBooking.Application.Customers.Queries.GetCustomers;

public class GetCustomersQuery : PaginationQuery, IRequest<PagedResult<CustomerDto>>
{
}
