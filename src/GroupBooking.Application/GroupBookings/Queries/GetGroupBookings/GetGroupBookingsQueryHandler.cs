using AutoMapper;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.GroupBookings.Queries.GetGroupBookings;

public class GetGroupBookingsQueryHandler : IRequestHandler<GetGroupBookingsQuery, PagedResult<GroupBookingDto>>
{
    private readonly IGenericRepository<GroupBookingEntity> _repository;
    private readonly IMapper _mapper;

    public GetGroupBookingsQueryHandler(IGenericRepository<GroupBookingEntity> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<GroupBookingDto>> Handle(GetGroupBookingsQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _repository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        return new PagedResult<GroupBookingDto>
        {
            Data = _mapper.Map<List<GroupBookingDto>>(pagedResult.Data),
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalRecords = pagedResult.TotalRecords
        };
    }
}
