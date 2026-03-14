using GroupBooking.Application.DTOs;
using MediatR;

namespace GroupBooking.Application.Passengers.Queries.GetPassengerById;

public record GetPassengerByIdQuery(Guid Id) : IRequest<PassengerDto?>;
