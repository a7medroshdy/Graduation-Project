using System.ComponentModel.DataAnnotations;

namespace Graduation_Project.ViewModels
{
    public class TrackViewModel
    {

        public int ID { get; set; }

        [StringLength(30,MinimumLength = 2 , ErrorMessage = "Name must be between 2 and 30 characters.")]
        [Required(ErrorMessage = "Track name is required.")]
        public string Name { get; set; }
    }
}
