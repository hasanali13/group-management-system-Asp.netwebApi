using GroupBooking.Application.DTOs;
using MediatR;

namespace GroupBooking.Application.Bookings.Queries.GetBookingById;

public record GetBookingByIdQuery(Guid Id) : IRequest<BookingDto?>;
