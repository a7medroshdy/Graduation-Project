using Graduation_Project.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Graduation_Project.Models
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public string DifficultyLevel { get; set; }

        [Required]
        public string TrackName { get; set; }

        // Foreign Key
        [Required]
        [ForeignKey("ApplicationUser")]
        public string InstructorID { get; set; }

        // Navigation Properties
        public ApplicationUser Teacher { get; set; }
        public ICollection<Quiz>? Quizzes { get; set; }
        public ICollection<Project>? Projects { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<LearningMaterial> LearningMaterials { get; set; } = new List<LearningMaterial>();
        public ICollection<CompletedMaterial> CompletedMaterials { get; set; } = new List<CompletedMaterial>();
    }
}