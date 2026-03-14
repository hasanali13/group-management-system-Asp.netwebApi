using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.Passengers.Commands.DeletePassenger;

public class DeletePassengerCommandHandler : IRequestHandler<DeletePassengerCommand, Unit>
{
    private readonly IGenericRepository<Passenger> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePassengerCommandHandler(IGenericRepository<Passenger> repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeletePassengerCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Passenger with ID {request.Id} not found.");

        await _repository.DeleteAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
