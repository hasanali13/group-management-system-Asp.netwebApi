using MediatR;

namespace GroupBooking.Application.GroupBookings.Commands.DeleteGroupBooking;

public record DeleteGroupBookingCommand(Guid Id) : IRequest<Unit>;
