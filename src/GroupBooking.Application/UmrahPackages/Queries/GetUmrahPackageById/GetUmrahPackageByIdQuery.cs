using GroupBooking.Application.DTOs;
using MediatR;

namespace GroupBooking.Application.UmrahPackages.Queries.GetUmrahPackageById;

public record GetUmrahPackageByIdQuery(Guid Id) : IRequest<UmrahPackageDto?>;
