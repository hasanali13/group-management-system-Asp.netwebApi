using GroupBooking.Domain.Enums;
using MediatR;

namespace GroupBooking.Application.Bookings.Commands.UpdateBooking;

public class UpdateBookingCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public string VoucherNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public BookingStatus Status { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Nights { get; set; }
    public int Rooms { get; set; }
    public string Options { get; set; } = string.Empty;
    public string? GuestName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? PassportNumber { get; set; }
    public string? Nationality { get; set; }
    public string? TagsName { get; set; }
    public string? SubAgent { get; set; }
    public string? EmergencyContact { get; set; }
    public string? SpecialRequests { get; set; }
    public string? RoomType { get; set; }
    public string? PackageType { get; set; }
    public int Adults { get; set; }
    public int Children { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal SalesCost { get; set; }
    public decimal PurchaseCost { get; set; }
}
