using GroupBooking.Domain.Common;
using GroupBooking.Domain.Enums;

namespace GroupBooking.Domain.Entities;

public class Voucher : BaseEntity
{
    public string VoucherNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string ReceivedFrom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public VoucherStatus Status { get; set; } = VoucherStatus.Pending;
}
