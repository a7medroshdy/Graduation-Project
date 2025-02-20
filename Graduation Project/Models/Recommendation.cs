using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Graduation_Project.Models
{
    public class Recommendation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TrackName { get; set; }

        [Required]
        public string Skills { get; set; }

        public string? Feedback { get; set; }

        // Foreign Key
        [Required]
        [ForeignKey("Student")]
        public string StudentId { get; set; }

        // Navigation Property
        public ApplicationUser Student { get; set; }
    }
}