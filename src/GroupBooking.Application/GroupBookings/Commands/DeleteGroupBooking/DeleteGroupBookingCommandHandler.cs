using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.GroupBookings.Commands.DeleteGroupBooking;

public class DeleteGroupBookingCommandHandler : IRequestHandler<DeleteGroupBookingCommand, Unit>
{
    private readonly IGenericRepository<GroupBookingEntity> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteGroupBookingCommandHandler(IGenericRepository<GroupBookingEntity> repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteGroupBookingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"GroupBooking with ID {request.Id} not found.");

        await _repository.DeleteAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
