using MediatR;

namespace GroupBooking.Application.Employees.Commands.DeleteEmployee;

public record DeleteEmployeeCommand(Guid Id) : IRequest<Unit>;
