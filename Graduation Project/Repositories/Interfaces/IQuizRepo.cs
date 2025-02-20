using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IQuizRepo : IRepository<Quiz>
    {
       
        public Quiz GetByName(string Title , string CourseName);
        public List<Quiz> GetByCourseName(string CourseName);

    }
}
