using Graduation_Project.Models;
using Graduation_Project.ViewModels.Course;

namespace Graduation_Project.ViewModels
{
    public class DashboardViewModel
    {
        public Recommendation? LastRecommendation { get; set; }
        public List<Tuple<ShowAllCourseViewModel, int>>? CoursesProgress { get; set; }
    }
}