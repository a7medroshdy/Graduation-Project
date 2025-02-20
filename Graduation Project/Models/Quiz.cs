using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Graduation_Project.Models
{
    public class Quiz
    {
        [Key]
        public int QuizID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Type { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [RegularExpression(@"^.{3,100}$", ErrorMessage = "Description must be 3-100 characters")]
        public string Description { get; set; }

        // Foreign Key
        [Required]
        [ForeignKey("Course")]
        public int CourseID { get; set; }

        // Navigation Properties
        public Course Course { get; set; }
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<QuizResult>? QuizResults { get; set; }
    }
}