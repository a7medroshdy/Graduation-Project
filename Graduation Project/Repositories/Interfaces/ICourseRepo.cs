using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface ICourseRepo : IRepository<Course>
    {
        public Task<List<Quiz>?> GetAllQuizzesAsync(Course course);
        public Task<Course?> GetByName(string CourseName);
    }
}
