using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IQuestionRepo : IRepository<Question>
    {
        public Question GetById(int id);
        public void Add(Question q);
        public void Delete(int id);
        public void Save();
        //public Question GetByName(string QuestionName);
        public Task<List<Question>> GetByQuizName(string QuizName , string CourseName);
    }
}
