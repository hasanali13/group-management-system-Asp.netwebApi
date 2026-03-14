using AutoMapper;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.Passengers.Commands.CreatePassenger;

public class CreatePassengerCommandHandler : IRequestHandler<CreatePassengerCommand, Guid>
{
    private readonly IGenericRepository<Passenger> _passengerRepo;
    private readonly IGenericRepository<GroupBookingEntity> _groupRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreatePassengerCommandHandler(
        IGenericRepository<Passenger> passengerRepo,
        IGenericRepository<GroupBookingEntity> groupRepo,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _passengerRepo = passengerRepo;
        _groupRepo = groupRepo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreatePassengerCommand request, CancellationToken cancellationToken)
    {
        var group = await _groupRepo.GetByIdAsync(request.GroupBookingId, cancellationToken)
            ?? throw new KeyNotFoundException($"GroupBooking with ID {request.GroupBookingId} not found.");

        if (group.AvailableSeats <= 0)
            throw new InvalidOperationException("No available seats in this group booking.");

        var entity = _mapper.Map<Passenger>(request);
        entity.Id = Guid.NewGuid();
        entity.CreatedAt = DateTime.UtcNow;
        entity.Status = Domain.Enums.PassengerStatus.Confirmed;

        group.BookedSeats++;
        group.AvailableSeats--;
        group.UpdatedAt = DateTime.UtcNow;

        await _passengerRepo.AddAsync(entity, cancellationToken);
        await _groupRepo.UpdateAsync(group, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
