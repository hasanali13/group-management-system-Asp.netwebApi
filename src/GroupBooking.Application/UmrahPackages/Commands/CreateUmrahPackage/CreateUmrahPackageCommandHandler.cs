using AutoMapper;
using GroupBooking.Domain.Entities;
using GroupBooking.Domain.Interfaces;
using MediatR;

namespace GroupBooking.Application.UmrahPackages.Commands.CreateUmrahPackage;

public class CreateUmrahPackageCommandHandler : IRequestHandler<CreateUmrahPackageCommand, Guid>
{
    private readonly IGenericRepository<UmrahPackage> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateUmrahPackageCommandHandler(IGenericRepository<UmrahPackage> repository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateUmrahPackageCommand request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<UmrahPackage>(request);
        entity.Id = Guid.NewGuid();
        entity.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
