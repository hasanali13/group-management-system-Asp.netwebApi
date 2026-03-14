using GroupBooking.Application.Common;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using MediatR;

namespace GroupBooking.Application.Employees.Queries.GetEmployees;

public class GetEmployeesQuery : PaginationQuery, IRequest<PagedResult<EmployeeDto>>
{
}
