using GroupBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroupBooking.Infrastructure.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.VoucherNo).HasMaxLength(50).IsRequired();
        builder.HasIndex(b => b.VoucherNo).IsUnique();
        builder.Property(b => b.FullName).HasMaxLength(200).IsRequired();
        builder.Property(b => b.HotelName).HasMaxLength(200).IsRequired();
        builder.Property(b => b.City).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Options).HasMaxLength(500);
        builder.Property(b => b.GuestName).HasMaxLength(200);
        builder.Property(b => b.Email).HasMaxLength(200);
        builder.Property(b => b.Phone).HasMaxLength(50);
        builder.Property(b => b.PassportNumber).HasMaxLength(50);
        builder.Property(b => b.Nationality).HasMaxLength(100);
        builder.Property(b => b.TagsName).HasMaxLength(500);
        builder.Property(b => b.SubAgent).HasMaxLength(200);
        builder.Property(b => b.EmergencyContact).HasMaxLength(200);
        builder.Property(b => b.SpecialRequests).HasMaxLength(1000);
        builder.Property(b => b.RoomType).HasMaxLength(100);
        builder.Property(b => b.PackageType).HasMaxLength(100);
        builder.Property(b => b.TotalAmount).HasPrecision(18, 2);
        builder.Property(b => b.SalesCost).HasPrecision(18, 2);
        builder.Property(b => b.PurchaseCost).HasPrecision(18, 2);
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);
    }
}
