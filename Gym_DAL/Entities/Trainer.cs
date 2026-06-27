using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Gym_DAL.Entities;

public class Trainer
{
    [Key]
    public int TrainerId { get; set; }
 
    [Required, MaxLength(100)]
    public string Name { get; set; }
 
    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; }
 
    [Required]
    [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Egyptian phone format required")]
    public string Phone { get; set; }
 
    [Required]
    public DateTime DateOfBirth { get; set; }
 
    [Required, MaxLength(10)]
    public string Gender { get; set; }
 
    [MaxLength(200)]
    public string Address { get; set; }

    [Required, MaxLength(50)] public string Specialty { get; set; } = null!;
 
    public DateTime HireDate { get; set; } = DateTime.Now;
    
    [Required]
    public string PhotoPath { get; set; }
 
    // Navigation
    public ICollection<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
}