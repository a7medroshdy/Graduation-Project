using Graduation_Project.Models;
using System.ComponentModel.DataAnnotations;

namespace Graduation_Project.ViewModels.Course
{
    public class CourseViewModel
    {

        public int ID { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Title must be between 2 and 30 characters.")]
        public string Title { get; set; }


        [StringLength(300, MinimumLength = 3, ErrorMessage = "Description must be between 3 and 300 characters.")]
        public string Description { get; set; }


        [Required(ErrorMessage = "Difficulty Level is required.")]
        [Display(Name = "Difficulty Level")]
        public string DifficultyLevel { get; set; }


        [Required(ErrorMessage = "At least one track must be selected.")]
        [Display(Name = "Select Tracks")]
        public List<int> SelectedTrackIds { get; set; } = new List<int>(); // Stores selected track IDs

        public List<Track> AvailableTracks { get; set; } = new List<Track>(); // Used to populate the dropdown/multiselect in the form
    }
}
