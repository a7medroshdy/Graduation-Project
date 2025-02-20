using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Graduation_Project.Models
{
    public class QuizResult
    {
        [Key]
        public int ResultID { get; set; }

        // Foreign Keys
        [Required]
        [ForeignKey("Student")]
        public string StudentID { get; set; }

        [Required]
        [ForeignKey("Quiz")]
        public int QuizID { get; set; }

        [Required]
        public int Score { get; set; }

        [Required]
        public DateTime AttemptDate { get; set; }

        // Navigation Properties
        public ApplicationUser Student { get; set; }
        public Quiz Quiz { get; set; }
    }
}