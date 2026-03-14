using GroupBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GroupBooking.Infrastructure.Configurations;

public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
{
    public void Configure(EntityTypeBuilder<Assessment> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.PilgrimName).HasMaxLength(200).IsRequired();
        builder.Property(a => a.PassportNumber).HasMaxLength(50).IsRequired();
        builder.Property(a => a.Assessor).HasMaxLength(200);
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
    }
}
