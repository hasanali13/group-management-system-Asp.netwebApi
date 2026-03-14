using MediatR;

namespace GroupBooking.Application.Customers.Commands.DeleteCustomer;

public record DeleteCustomerCommand(Guid Id) : IRequest<Unit>;
