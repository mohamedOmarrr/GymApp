using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Gym_DAL.Entities;

public class MembershipPlan
{
    [Key]
    public int PlanId { get; set; }
 
    [Required, MaxLength(100)]
    public string Name { get; set; }
 
    public ICollection<PlanFeature> Features { get; set; } = new List<PlanFeature>();
 
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }
 
    [Required, Range(1, 365)]
    public int DurationInDays { get; set; }
 
    public bool IsActive { get; set; } = true;
 
    // Navigation
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}

public class PlanFeature
{
    [Key]
    public int PlanFeatureId { get; set; }

    [Required, MaxLength(200)]
    public string Feature { get; set; }

    public int PlanId { get; set; }  // FK
    public MembershipPlan Plan { get; set; }
}