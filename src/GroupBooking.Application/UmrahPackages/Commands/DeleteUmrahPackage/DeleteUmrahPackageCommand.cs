using MediatR;

namespace GroupBooking.Application.UmrahPackages.Commands.DeleteUmrahPackage;

public record DeleteUmrahPackageCommand(Guid Id) : IRequest<Unit>;
