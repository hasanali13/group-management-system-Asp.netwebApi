using GroupBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroupBooking.Infrastructure.Configurations;

public class GroupBookingConfiguration : IEntityTypeConfiguration<GroupBookingEntity>
{
    public void Configure(EntityTypeBuilder<GroupBookingEntity> builder)
    {
        builder.HasKey(g => g.Id);
        builder.Property(g => g.GroupName).HasMaxLength(200).IsRequired();
        builder.Property(g => g.FlightDetails).HasMaxLength(500);
        builder.Property(g => g.Destination).HasMaxLength(200).IsRequired();
        builder.Property(g => g.AgentName).HasMaxLength(200);
        builder.Property(g => g.TotalValue).HasPrecision(18, 2);
        builder.Property(g => g.PricePerSeat).HasPrecision(18, 2);
        builder.Property(g => g.GroupType).HasConversion<string>().HasMaxLength(20);
        builder.Property(g => g.Status).HasConversion<string>().HasMaxLength(20);

        builder.Property(g => g.SubAgents)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

        builder.HasMany(g => g.Passengers)
            .WithOne(p => p.GroupBooking)
            .HasForeignKey(p => p.GroupBookingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
