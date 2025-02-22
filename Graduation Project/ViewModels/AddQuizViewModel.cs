using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Graduation_Project.ViewModels
{
    public class AddQuizViewModel
    {
        [Required(ErrorMessage = "Title is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s]{3,20}$", ErrorMessage = "Title must be 3-20 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Difficulty Level is required")]
        public string DifficultyLevel { get; set; }

        [Display(Name = "Course Name")]
        [Required(ErrorMessage = "Course Name is required")]
        [RegularExpression(@"^.{2,20}$", ErrorMessage = "Course Name must be 2-20 characters")]
        public string CourseName { get; set; }
    }
}
