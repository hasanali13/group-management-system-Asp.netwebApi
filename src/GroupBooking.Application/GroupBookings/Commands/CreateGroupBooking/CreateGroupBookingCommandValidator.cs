using FluentValidation;

namespace GroupBooking.Application.GroupBookings.Commands.CreateGroupBooking;

public class CreateGroupBookingCommandValidator : AbstractValidator<CreateGroupBookingCommand>
{
    public CreateGroupBookingCommandValidator()
    {
        RuleFor(x => x.GroupName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AgentName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TotalSeats).GreaterThan(0);
        RuleFor(x => x.PricePerSeat).GreaterThan(0);
        RuleFor(x => x.ReturnDate).GreaterThan(x => x.DepartureDate);
    }
}
