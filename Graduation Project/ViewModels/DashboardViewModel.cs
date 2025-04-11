using Graduation_Project.Models;


namespace Graduation_Project.ViewModels
{
    public class DashboardViewModel
    {
        public int CourseCnt { get; set; }
        public int QuizCnt { get; set; }
        public Recommendation? LastRecommendation { get; set; }
        public List<Tuple<Models.Course, float>>? CoursesProgress { get; set; }
    }
}
