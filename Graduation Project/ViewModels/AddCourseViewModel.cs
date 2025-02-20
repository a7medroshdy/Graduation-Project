using System.ComponentModel.DataAnnotations;

namespace Graduation_Project.ViewModels
{
    public class AddCourseViewModel
    {
        [Required(ErrorMessage = ("Title is required."))]
        [RegularExpression(@"^.{2,20}$", ErrorMessage = "Title must be 2-20 characters.")]
        public string Title { get; set; }


        [Required(ErrorMessage = ("Description is required."))]
        [RegularExpression(@"^.{3,300}$", ErrorMessage = "Description must be 3-300 characters.")]
        public string Description { get; set; }


        [Required(ErrorMessage = "Difficulty Level is required.")]
        [Display(Name = "Difficulty Level")]
        public string DifficultyLevel { get; set; }


        [Required(ErrorMessage ="Track Name is required.")]
        [Display(Name = "Track Name")]
        public string TrackName { get; set; }


        [Required(ErrorMessage = "Instructor Email is required.")]
        [Display(Name = "Instructor Email")]
        [DataType(DataType.EmailAddress)]
        public string InstructorEmail { get; set; }

    }
}
