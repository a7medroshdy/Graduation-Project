using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IQuizRepo : IRepository<Quiz>
    {
        public Quiz GetById(int id);
        public void Add(Quiz q);
        public void Delete(int id);
        public void Save();
        public Task<Quiz> GetByName(string Title , string CourseName);
        public Task<List<Quiz>> GetByCourseName(string CourseName);
    }
}
