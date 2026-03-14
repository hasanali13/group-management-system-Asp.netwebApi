using AutoMapper;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.Bookings.Queries.GetBookings;

public class GetBookingsQueryHandler : IRequestHandler<GetBookingsQuery, PagedResult<BookingDto>>
{
    private readonly IGenericRepository<Booking> _repository;
    private readonly IMapper _mapper;

    public GetBookingsQueryHandler(IGenericRepository<Booking> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<BookingDto>> Handle(GetBookingsQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _repository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        return new PagedResult<BookingDto>
        {
            Data = _mapper.Map<List<BookingDto>>(pagedResult.Data),
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalRecords = pagedResult.TotalRecords
        };
    }
}
