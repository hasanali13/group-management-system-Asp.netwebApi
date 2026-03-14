using GroupBooking.Domain.Common;
using GroupBooking.Domain.Enums;

namespace GroupBooking.Domain.Entities;

public class Client : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
}
