using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class QuestionRepo : Repository<Question> , IQuestionRepo
    {
        ApplicationDBContext _context;
        IQuizRepo quizRepo;
        public QuestionRepo(ApplicationDBContext context , IQuizRepo quizRepo ) : base(context)
        {
            _context = context;
            this.quizRepo = quizRepo;

        }

        public List<Question> GetByQuizName(string QuizName , string CourseName)
        {
            Quiz quiz = quizRepo.GetByName(QuizName , CourseName);
            return _context.Questions.Where(q => q.QuizID == quiz.QuizID).ToList();
        }

    }
}
