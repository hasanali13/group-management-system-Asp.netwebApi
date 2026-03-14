using GroupBooking.Domain.Common;
using GroupBooking.Domain.Enums;

namespace GroupBooking.Domain.Entities;

public class Account : BaseEntity
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public AccountType AccountType { get; set; }
    public string? ParentAccount { get; set; }
    public decimal Balance { get; set; }
    public bool IsActive { get; set; } = true;
}
