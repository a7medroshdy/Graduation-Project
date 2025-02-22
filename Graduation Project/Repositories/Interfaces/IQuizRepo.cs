using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IQuizRepo : IRepository<Quiz>
    {
        public Task<Quiz?> GetByName(string Title);
        public Task<List<Quiz>> GetByCourseName(string CourseName);
    }
}
