namespace GroupBooking.Application.DTOs;

public class PassengerDto
{
    public Guid Id { get; set; }
    public Guid GroupBookingId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PassportNumber { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public DateOnly PassportExpiry { get; set; }
    public string VisaType { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string? SeatNumber { get; set; }
    public string SubAgent { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
    public string? SpecialRequirements { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
