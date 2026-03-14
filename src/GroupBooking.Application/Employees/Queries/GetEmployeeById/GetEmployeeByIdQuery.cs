using GroupBooking.Application.DTOs;
using MediatR;

namespace GroupBooking.Application.Employees.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(Guid Id) : IRequest<EmployeeDto?>;
