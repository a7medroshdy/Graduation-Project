using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Graduation_Project.Models
{
    public class LearningMaterial
    {
        [Key]
        public int MaterialID { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public string Content { get; set; }

        // Foreign Key
        [Required]
        [ForeignKey("Course")]
        public int CourseID { get; set; }

        // Navigation Properties
        public Course Course { get; set; }
        public ICollection<CompletedMaterial> CompletedMaterials { get; set; } = new List<CompletedMaterial>();
    }
}