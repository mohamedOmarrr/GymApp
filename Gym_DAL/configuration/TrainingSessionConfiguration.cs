using Gym_DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_DAL.configuration;

public class TrainingSessionConfiguration : IEntityTypeConfiguration<TrainingSession>
{
    public void Configure(EntityTypeBuilder<TrainingSession> builder)
    {
        // Store Category enum as string in DB
        builder.Property(s => s.Category).HasConversion<string>();
 
        // Check constraint: EndDate must be after StartDate
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Session_EndAfterStart",
            "[EndDate] > [StartDate]"));
    }
}