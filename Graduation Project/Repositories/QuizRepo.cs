using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class QuizRepo : Repository<Quiz> , IQuizRepo
    {
        ApplicationDBContext context;
        ICourseRepo courseRepo;

        public QuizRepo(ApplicationDBContext context , ICourseRepo courseRepo) : base(context)
        {
            this.context = context;
            this.courseRepo = courseRepo;
        }

       
        public Quiz GetByName(string Title , string CourseName)
        {
            Course course = courseRepo.GetByName(CourseName);
            return context.Quizzes.SingleOrDefault(q=>q.Title == Title && q.CourseID==course.CourseID);   
        }

        public List<Quiz> GetByCourseName(string CourseName)
        {
            Course course = courseRepo.GetByName(CourseName);
            return context.Quizzes.Where(q => q.CourseID == course.CourseID).ToList();
        }
       
    }
}
