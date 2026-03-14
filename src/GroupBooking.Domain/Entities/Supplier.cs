using GroupBooking.Domain.Common;
using GroupBooking.Domain.Enums;

namespace GroupBooking.Domain.Entities;

public class Supplier : BaseEntity
{
    public string SupplierName { get; set; } = string.Empty;
    public SupplierCategory Category { get; set; }
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
    public double Rating { get; set; }
    public int TotalOrders { get; set; }
}
