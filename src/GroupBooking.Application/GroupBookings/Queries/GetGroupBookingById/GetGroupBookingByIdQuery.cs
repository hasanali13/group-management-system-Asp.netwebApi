using GroupBooking.Application.DTOs;
using MediatR;

namespace GroupBooking.Application.GroupBookings.Queries.GetGroupBookingById;

public record GetGroupBookingByIdQuery(Guid Id) : IRequest<GroupBookingDto?>;
