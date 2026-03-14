using GroupBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroupBooking.Infrastructure.Configurations;

public class PaymentVoucherConfiguration : IEntityTypeConfiguration<PaymentVoucher>
{
    public void Configure(EntityTypeBuilder<PaymentVoucher> builder)
    {
        builder.HasKey(pv => pv.Id);
        builder.Property(pv => pv.VoucherNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(pv => pv.VoucherNumber).IsUnique();
        builder.Property(pv => pv.Currency).HasMaxLength(10);
        builder.Property(pv => pv.PaidTo).HasMaxLength(200);
        builder.Property(pv => pv.Description).HasMaxLength(1000);
        builder.Property(pv => pv.ApprovedBy).HasMaxLength(200);
        builder.Property(pv => pv.Amount).HasPrecision(18, 2);
        builder.Property(pv => pv.PaymentMethod).HasConversion<string>().HasMaxLength(20);
        builder.Property(pv => pv.Status).HasConversion<string>().HasMaxLength(20);
    }
}
