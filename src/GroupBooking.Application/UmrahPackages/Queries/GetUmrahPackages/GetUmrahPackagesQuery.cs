using GroupBooking.Application.Common;
using GroupBooking.Application.DTOs;
using GroupBooking.Domain.Common;
using MediatR;

namespace GroupBooking.Application.UmrahPackages.Queries.GetUmrahPackages;

public class GetUmrahPackagesQuery : PaginationQuery, IRequest<PagedResult<UmrahPackageDto>>
{
}
