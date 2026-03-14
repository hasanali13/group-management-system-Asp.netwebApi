using MediatR;

namespace GroupBooking.Application.Bookings.Commands.DeleteBooking;

public record DeleteBookingCommand(Guid Id) : IRequest<Unit>;
