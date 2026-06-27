using Gym_DAL.Entities;
using Gym_DAL.seed;
using Microsoft.EntityFrameworkCore;

namespace Gym_DAL.context;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
        
    }
 
    public DbSet<Member>          Members          { get; set; }
    public DbSet<HealthRecord>    HealthRecords    { get; set; }
    public DbSet<Trainer>         Trainers         { get; set; }
    public DbSet<TrainingSession> TrainingSessions { get; set; }
    public DbSet<MembershipPlan>  MembershipPlans  { get; set; }
    public DbSet<Membership>      Memberships      { get; set; }
 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply Fluent API configurations (relationships + constraints only)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
 
        // Seed Data
        SeedData.Seed(modelBuilder);
 
        base.OnModelCreating(modelBuilder);
    }
}