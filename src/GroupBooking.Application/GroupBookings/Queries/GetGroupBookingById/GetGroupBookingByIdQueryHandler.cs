using AutoMapper;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.GroupBookings.Queries.GetGroupBookingById;

public class GetGroupBookingByIdQueryHandler : IRequestHandler<GetGroupBookingByIdQuery, GroupBookingDto?>
{
    private readonly IGenericRepository<GroupBookingEntity> _repository;
    private readonly IMapper _mapper;

    public GetGroupBookingByIdQueryHandler(IGenericRepository<GroupBookingEntity> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<GroupBookingDto?> Handle(GetGroupBookingByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return entity is null ? null : _mapper.Map<GroupBookingDto>(entity);
    }
}
