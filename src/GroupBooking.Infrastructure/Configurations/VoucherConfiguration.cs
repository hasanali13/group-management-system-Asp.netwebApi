using GroupBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroupBooking.Infrastructure.Configurations;

public class VoucherConfiguration : IEntityTypeConfiguration<Voucher>
{
    public void Configure(EntityTypeBuilder<Voucher> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.VoucherNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(v => v.VoucherNumber).IsUnique();
        builder.Property(v => v.Currency).HasMaxLength(10);
        builder.Property(v => v.ReceivedFrom).HasMaxLength(200);
        builder.Property(v => v.Description).HasMaxLength(1000);
        builder.Property(v => v.Amount).HasPrecision(18, 2);
        builder.Property(v => v.PaymentMethod).HasConversion<string>().HasMaxLength(20);
        builder.Property(v => v.Status).HasConversion<string>().HasMaxLength(20);
    }
}
