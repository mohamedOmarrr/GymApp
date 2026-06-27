using Gym_DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_DAL.configuration;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        // Unique constraints (can't be done via Attribute)
        builder.HasIndex(m => m.Email).IsUnique();
        builder.HasIndex(m => m.Phone).IsUnique();
 
        // 1-to-1 → Member has one HealthRecord
        builder.HasOne(m => m.HealthRecord)
            .WithOne(h => h.Member)
            .HasForeignKey<HealthRecord>(h => h.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
 
        // 1-to-Many → Member has many Memberships
        builder.HasMany(m => m.Memberships)
            .WithOne(ms => ms.Member)
            .HasForeignKey(ms => ms.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}