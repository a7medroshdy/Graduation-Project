using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Graduation_Project.Models
{
    public class Recommendation
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string TrackName { get; set; }

        [Required]
        public string Skills { get; set; }

        public string? Feedback { get; set; }

        // Foreign Key
        [Required]
        [ForeignKey("Student")]
        public string StudentID { get; set; }

        // Navigation Property
        public ApplicationUser Student { get; set; }
    }
}