using GroupBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroupBooking.Infrastructure.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.AccountCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(a => a.AccountCode).IsUnique();
        builder.Property(a => a.AccountName).HasMaxLength(200).IsRequired();
        builder.Property(a => a.ParentAccount).HasMaxLength(200);
        builder.Property(a => a.Balance).HasPrecision(18, 2);
        builder.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);
    }
}
