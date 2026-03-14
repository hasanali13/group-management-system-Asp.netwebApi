using GroupBooking.Domain.Common;
using GroupBooking.Domain.Enums;

namespace GroupBooking.Domain.Entities;

public class GroupBookingEntity : BaseEntity
{
    public string GroupName { get; set; } = string.Empty;
    public string FlightDetails { get; set; } = string.Empty;
    public DateOnly DepartureDate { get; set; }
    public DateOnly ReturnDate { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
    public int BookedSeats { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public GroupType GroupType { get; set; }
    public GroupBookingStatus Status { get; set; } = GroupBookingStatus.Active;
    public decimal TotalValue { get; set; }
    public decimal PricePerSeat { get; set; }
    public List<string> SubAgents { get; set; } = [];

    // Navigation
    public ICollection<Passenger> Passengers { get; set; } = [];
}
