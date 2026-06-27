using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Gym_DAL.Entities;


public class Member
{
    [Key]
    public int MemberId { get; set; }
 
    [Required, MaxLength(100)]
    public string Name { get; set; }
 
    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; }
 
    [Required]
    [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Egyptian phone format required (010/011/012/015 + 8 digits)")]
    public string Phone { get; set; }
 
    [Required]
    public DateTime DateOfBirth { get; set; }
 
    [Required, MaxLength(10)]
    public string Gender { get; set; }
 
    [MaxLength(20)]
    public string BuildingNumber { get; set; }
 
    [MaxLength(150)]
    public string Street { get; set; }
 
    [MaxLength(100)]
    public string City { get; set; }
 
    [Required]
    public string PhotoPath { get; set; }
 
    // Navigation
    public HealthRecord HealthRecord { get; set; }
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
 
 
// ================================================================
// HEALTH RECORD  (1-to-1 with Member)
// ================================================================
 
public class HealthRecord
{
    [Key]
    public int HealthRecordId { get; set; }
 
    public int MemberId { get; set; }   // FK — relationship configured via Fluent API
 
    public float? Height { get; set; }
    public float? Weight { get; set; }
 
    [MaxLength(10)]
    public string BloodType { get; set; }
 
    [MaxLength(500)]
    public string Notes { get; set; }
 
    // Navigation
    public Member Member { get; set; }
}
