using MediatR;

namespace GroupBooking.Application.Passengers.Commands.DeletePassenger;

public record DeletePassengerCommand(Guid Id) : IRequest<Unit>;
