using Gym_DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_DAL.configuration;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        // Unique constraints
        builder.HasIndex(t => t.Email).IsUnique();
        builder.HasIndex(t => t.Phone).IsUnique();
 
        // Store Specialty enum as string in DB
        builder.Property(t => t.Specialty).HasConversion<string>();
 
        // 1-to-Many → Trainer has many Sessions
        builder.HasMany(t => t.Sessions)
            .WithOne(s => s.Trainer)
            .HasForeignKey(s => s.TrainerId)
            .OnDelete(DeleteBehavior.Restrict); // cannot delete trainer with future sessions
    }
}