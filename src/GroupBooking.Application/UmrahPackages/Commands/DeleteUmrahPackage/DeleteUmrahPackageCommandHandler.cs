using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.UmrahPackages.Commands.DeleteUmrahPackage;

public class DeleteUmrahPackageCommandHandler : IRequestHandler<DeleteUmrahPackageCommand, Unit>
{
    private readonly IGenericRepository<UmrahPackage> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUmrahPackageCommandHandler(IGenericRepository<UmrahPackage> repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteUmrahPackageCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"UmrahPackage with ID {request.Id} not found.");

        await _repository.DeleteAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
