using GroupBooking.Application.Common;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using MediatR;

namespace GroupBooking.Application.GroupBookings.Queries.GetGroupBookings;

public class GetGroupBookingsQuery : PaginationQuery, IRequest<PagedResult<GroupBookingDto>>
{
}
