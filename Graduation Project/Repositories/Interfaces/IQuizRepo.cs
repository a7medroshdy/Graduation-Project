using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IQuizRepo : IRepository<Quiz>
    {
        public Quiz GetById(int id);
       
        public Task<Quiz> GetByName(string Title , string CourseName);
        public Task<List<Quiz>> GetByCourseName(string CourseName);
    }
}
