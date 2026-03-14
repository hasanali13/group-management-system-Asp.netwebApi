using AutoMapper;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.UmrahPackages.Queries.GetUmrahPackages;

public class GetUmrahPackagesQueryHandler : IRequestHandler<GetUmrahPackagesQuery, PagedResult<UmrahPackageDto>>
{
    private readonly IGenericRepository<UmrahPackage> _repository;
    private readonly IMapper _mapper;

    public GetUmrahPackagesQueryHandler(IGenericRepository<UmrahPackage> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<UmrahPackageDto>> Handle(GetUmrahPackagesQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _repository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        return new PagedResult<UmrahPackageDto>
        {
            Data = _mapper.Map<List<UmrahPackageDto>>(pagedResult.Data),
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalRecords = pagedResult.TotalRecords
        };
    }
}
