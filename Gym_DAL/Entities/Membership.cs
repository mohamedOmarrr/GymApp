using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym_DAL.Entities;

public class Membership
{
    [Key]
    public int MembershipId { get; set; }
 
    [Required]
    public int MemberId { get; set; }   // FK — relationship via Fluent API
 
    [Required]
    public int PlanId { get; set; }     // FK — relationship via Fluent API
 
    [Required]
    public DateTime StartDate { get; set; }
 
    [Required]
    public DateTime EndDate { get; set; }
 
    // Computed — not stored in DB
    [NotMapped]
    public bool IsExpired => DateTime.Now > EndDate;
 
    // Navigation
    public Member Member { get; set; }
    public MembershipPlan Plan { get; set; }
}