using GroupBooking.Application.DTOs;
using MediatR;

namespace GroupBooking.Application.Customers.Queries.GetCustomerById;

public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;
