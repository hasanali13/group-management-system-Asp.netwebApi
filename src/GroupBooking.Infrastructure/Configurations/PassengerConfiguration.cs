using GroupBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroupBooking.Infrastructure.Configurations;

public class PassengerConfiguration : IEntityTypeConfiguration<Passenger>
{
    public void Configure(EntityTypeBuilder<Passenger> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.PassportNumber).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Nationality).HasMaxLength(100);
        builder.Property(p => p.SeatNumber).HasMaxLength(20);
        builder.Property(p => p.SubAgent).HasMaxLength(200);
        builder.Property(p => p.EmergencyContact).HasMaxLength(200);
        builder.Property(p => p.SpecialRequirements).HasMaxLength(1000);
        builder.Property(p => p.VisaType).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.Gender).HasConversion<string>().HasMaxLength(10);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
    }
}
