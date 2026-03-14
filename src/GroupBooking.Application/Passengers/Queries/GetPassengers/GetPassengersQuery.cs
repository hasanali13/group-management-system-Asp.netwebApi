using GroupBooking.Application.Common;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using MediatR;

namespace GroupBooking.Application.Passengers.Queries.GetPassengers;

public class GetPassengersQuery : PaginationQuery, IRequest<PagedResult<PassengerDto>>
{
    public Guid? GroupBookingId { get; set; }
}
