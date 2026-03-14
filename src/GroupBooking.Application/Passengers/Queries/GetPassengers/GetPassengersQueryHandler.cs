using AutoMapper;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.Passengers.Queries.GetPassengers;

public class GetPassengersQueryHandler : IRequestHandler<GetPassengersQuery, PagedResult<PassengerDto>>
{
    private readonly IPassengerRepository _passengerRepository;
    private readonly IGenericRepository<Passenger> _genericRepository;
    private readonly IMapper _mapper;

    public GetPassengersQueryHandler(IPassengerRepository passengerRepository, IGenericRepository<Passenger> genericRepository, IMapper mapper)
    {
        _passengerRepository = passengerRepository;
        _genericRepository = genericRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<PassengerDto>> Handle(GetPassengersQuery request, CancellationToken cancellationToken)
    {
        PagedResult<Passenger> pagedResult;

        if (request.GroupBookingId.HasValue)
        {
            pagedResult = await _passengerRepository.GetByGroupBookingIdAsync(
                request.GroupBookingId.Value, request.PageNumber, request.PageSize, cancellationToken);
        }
        else
        {
            pagedResult = await _genericRepository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);
        }

        return new PagedResult<PassengerDto>
        {
            Data = _mapper.Map<List<PassengerDto>>(pagedResult.Data),
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalRecords = pagedResult.TotalRecords
        };
    }
}
