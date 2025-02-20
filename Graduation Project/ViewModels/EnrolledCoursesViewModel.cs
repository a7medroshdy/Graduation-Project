using System.ComponentModel.DataAnnotations;

namespace Graduation_Project.ViewModels
{
    public class EnrolledCoursesViewModel
    {
        public int ID { get; set; }
        public string Title { get; set; }

        public string Description { get; set; }

        public double Progress { get; set; }
    }
}
