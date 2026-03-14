namespace GroupBooking.Application.DTOs;

public class GroupBookingDto
{
    public Guid Id { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string FlightDetails { get; set; } = string.Empty;
    public DateOnly DepartureDate { get; set; }
    public DateOnly ReturnDate { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
    public int BookedSeats { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string GroupType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalValue { get; set; }
    public decimal PricePerSeat { get; set; }
    public List<string> SubAgents { get; set; } = [];
    public DateTime CreatedAt { get; set; }
}
