using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Gym_DAL.Entities;

public class TrainingSession
{
    [Key]
    public int SessionId { get; set; }
 
    [Required, MaxLength(300)]
    public string Description { get; set; }
 
    [Required, Range(1, 25)]
    public int Capacity { get; set; }
 
    [Required]
    public DateTime StartDate { get; set; }
 
    [Required]
    public DateTime EndDate { get; set; }
 
    // Computed — not stored in DB
    [NotMapped]
    public string Status
    {
        get
        {
            var now = DateTime.Now;
            if (now < StartDate) return "Upcoming";
            if (now > EndDate)   return "Completed";
            return "Ongoing";
        }
    }
 
    [Required]
    public int TrainerId { get; set; }   // FK — relationship via Fluent API

    [Required, MaxLength(50)] public string Category { get; set; } = null!;
 
    // Navigation
    public Trainer Trainer { get; set; }
}