using FluentValidation;

namespace GroupBooking.Application.Passengers.Commands.CreatePassenger;

public class CreatePassengerCommandValidator : AbstractValidator<CreatePassengerCommand>
{
    public CreatePassengerCommandValidator()
    {
        RuleFor(x => x.GroupBookingId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PassportNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Nationality).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EmergencyContact).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PassportExpiry).GreaterThan(DateOnly.FromDateTime(DateTime.UtcNow));
    }
}
