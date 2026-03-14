using GroupBooking.Domain.Enums;
using MediatR;

namespace GroupBooking.Application.GroupBookings.Commands.UpdateGroupBooking;

public class UpdateGroupBookingCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string FlightDetails { get; set; } = string.Empty;
    public DateOnly DepartureDate { get; set; }
    public DateOnly ReturnDate { get; set; }
    public int TotalSeats { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public GroupType GroupType { get; set; }
    public GroupBookingStatus Status { get; set; }
    public decimal PricePerSeat { get; set; }
    public List<string> SubAgents { get; set; } = [];
}
