using AutoMapper;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.Customers.Queries.GetCustomers;

public class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, PagedResult<CustomerDto>>
{
    private readonly IGenericRepository<Customer> _repository;
    private readonly IMapper _mapper;

    public GetCustomersQueryHandler(IGenericRepository<Customer> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await _repository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);

        return new PagedResult<CustomerDto>
        {
            Data = _mapper.Map<List<CustomerDto>>(pagedResult.Data),
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize,
            TotalRecords = pagedResult.TotalRecords
        };
    }
}
