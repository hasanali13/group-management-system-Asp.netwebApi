using AutoMapper;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.UmrahPackages.Queries.GetUmrahPackageById;

public class GetUmrahPackageByIdQueryHandler : IRequestHandler<GetUmrahPackageByIdQuery, UmrahPackageDto?>
{
    private readonly IGenericRepository<UmrahPackage> _repository;
    private readonly IMapper _mapper;

    public GetUmrahPackageByIdQueryHandler(IGenericRepository<UmrahPackage> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<UmrahPackageDto?> Handle(GetUmrahPackageByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return entity is null ? null : _mapper.Map<UmrahPackageDto>(entity);
    }
}
