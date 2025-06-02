using System.ComponentModel.DataAnnotations;

namespace Graduation_Project.ViewModels
{
    public class AddLearningMaterialViewModel
    {
        public int ID { get; set; }
        public int CourseID { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [RegularExpression(@"^.{3,20}$", ErrorMessage = "Title must be 3-20 characters and must contain only letters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Type is required")]
        [RegularExpression(@"^.{3,20}$",ErrorMessage="Type must be 3-20 characters.")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Content is required")]
        [RegularExpression(@"^.{3,300}$", ErrorMessage = "Title must be 3-300 characters and must contain only letters")]
        public string Url { get; set; }

        public Models.Course course { get; set; }
    }
}