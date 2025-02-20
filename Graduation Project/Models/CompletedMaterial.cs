using Graduation_Project.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Graduation_Project.Models
{
    public class CompletedMaterial
    {
        [Key]
        public int ID { get; set; }
        public int EnrollmentID { get; set; }

        [Required]
        [ForeignKey("Student")]
        public string StudentID { get; set; }

        [Required]
        [ForeignKey("Material")]
        public int MaterialID { get; set; }

        [Required]
        [ForeignKey("Course")]
        public int CourseID { get; set; }

        public string CourseName { get; set; }


        // Navigation Properties
        public Course Course { get; set; }
        public Enrollment Enrollment { get; set; }
        public ApplicationUser Student { get; set; }
        public LearningMaterial Material { get; set; }
    }
}