using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IQuestionRepo : IRepository<Question>
    {
       
        //public Question GetByName(string QuestionName);
        public List<Question> GetByQuizName(string QuizName , string CourseName);

    }
}
