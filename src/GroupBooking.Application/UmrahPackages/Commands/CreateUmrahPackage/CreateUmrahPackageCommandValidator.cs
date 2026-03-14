using FluentValidation;

namespace GroupBooking.Application.UmrahPackages.Commands.CreateUmrahPackage;

public class CreateUmrahPackageCommandValidator : AbstractValidator<CreateUmrahPackageCommand>
{
    public CreateUmrahPackageCommandValidator()
    {
        RuleFor(x => x.PackageName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PackageType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Duration).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Capacity).GreaterThan(0);
        RuleFor(x => x.MeccaHotel).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MedinaHotel).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ReturnDate).GreaterThan(x => x.DepartureDate);
    }
}
