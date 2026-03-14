using AutoMapper;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.GroupBookings.Commands.CreateGroupBooking;

public class CreateGroupBookingCommandHandler : IRequestHandler<CreateGroupBookingCommand, Guid>
{
    private readonly IGenericRepository<GroupBookingEntity> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateGroupBookingCommandHandler(IGenericRepository<GroupBookingEntity> repository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateGroupBookingCommand request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<GroupBookingEntity>(request);
        entity.Id = Guid.NewGuid();
        entity.CreatedAt = DateTime.UtcNow;
        entity.AvailableSeats = request.TotalSeats;
        entity.BookedSeats = 0;
        entity.TotalValue = request.TotalSeats * request.PricePerSeat;

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
