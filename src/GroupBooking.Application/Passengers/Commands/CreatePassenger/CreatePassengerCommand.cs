using GroupBooking.Domain.Enums;
using MediatR;

namespace GroupBooking.Application.Passengers.Commands.CreatePassenger;

public class CreatePassengerCommand : IRequest<Guid>
{
    public Guid GroupBookingId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PassportNumber { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public DateOnly PassportExpiry { get; set; }
    public VisaType VisaType { get; set; }
    public string Nationality { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public string? SeatNumber { get; set; }
    public string SubAgent { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
    public string? SpecialRequirements { get; set; }
}
