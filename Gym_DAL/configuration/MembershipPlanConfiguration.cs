using Gym_DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_DAL.configuration;

public class MembershipPlanConfiguration : IEntityTypeConfiguration<MembershipPlan>
{
    public void Configure(EntityTypeBuilder<MembershipPlan> builder)
    {
        // 1-to-Many → Plan has many Memberships
        builder.HasMany(p => p.Memberships)
            .WithOne(ms => ms.Plan)
            .HasForeignKey(ms => ms.PlanId)
            .OnDelete(DeleteBehavior.Restrict); // cannot deactivate plan with active memberships
        
        builder.HasMany(p => p.Features)
            .WithOne(f => f.Plan)
            .HasForeignKey(f => f.PlanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}