using GroupBooking.Application.Common;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using MediatR;

namespace GroupBooking.Application.Bookings.Queries.GetBookings;

public class GetBookingsQuery : PaginationQuery, IRequest<PagedResult<BookingDto>>
{
}
