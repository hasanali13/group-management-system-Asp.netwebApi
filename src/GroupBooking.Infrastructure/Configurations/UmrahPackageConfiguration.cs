using GroupBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroupBooking.Infrastructure.Configurations;

public class UmrahPackageConfiguration : IEntityTypeConfiguration<UmrahPackage>
{
    public void Configure(EntityTypeBuilder<UmrahPackage> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.PackageName).HasMaxLength(200).IsRequired();
        builder.Property(u => u.PackageType).HasMaxLength(100);
        builder.Property(u => u.MeccaHotel).HasMaxLength(200);
        builder.Property(u => u.MedinaHotel).HasMaxLength(200);
        builder.Property(u => u.PackageDescription).HasMaxLength(2000);
        builder.Property(u => u.Price).HasPrecision(18, 2);
    }
}
