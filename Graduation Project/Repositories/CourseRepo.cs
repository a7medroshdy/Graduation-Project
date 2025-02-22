using Graduation_Project.Data;
using Graduation_Project.Models;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class CourseRepo : Repository<Course>, ICourseRepo
    {
        ApplicationDBContext context;

        public CourseRepo(ApplicationDBContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<Course?> GetByName(string CourseName)
        {
            return await context.Courses.FirstOrDefaultAsync(c => c.Title == CourseName);
        }

        public async Task<List<Quiz>?> GetAllQuizzesAsync(Course course) {
            return await context.Quizzes.Where(q => q.CourseID == course.ID).ToListAsync();
        }
    }
}
