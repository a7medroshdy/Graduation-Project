using Graduation_Project.Data;
using Graduation_Project.Models;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class QuizRepo : Repository<Quiz>, IQuizRepo
    {
        ApplicationDBContext context;
        ICourseRepo courseRepo;

        public QuizRepo(ApplicationDBContext context, ICourseRepo courseRepo) : base(context)
        {
            this.context = context;
            this.courseRepo = courseRepo;
        }

        public async Task<List<Quiz>> GetByCourseIdAsync (int courseId)
        {
            return await context.Quizzes.Where(q => q.ID == courseId).ToListAsync();
        }

        public async Task<bool> HasResultAsync(int quizId, string studentId)
        {
            return await _context.QuizResults
                .AnyAsync(qr => qr.QuizID == quizId && qr.StudentID == studentId);
        }

        public async Task<List<int>> GetCompletedQuizIdsAsync(List<int> quizIds, string studentId)
        {
            return await _context.QuizResults
                .Where(qr => quizIds.Contains(qr.QuizID) && qr.StudentID == studentId)
                .Select(qr => qr.QuizID)
                .ToListAsync();
        }

        //public async Task<Quiz?> GetByNameAsync(string Title)
        //{
        //    return await context.Quizzes.FirstOrDefaultAsync(q => q.Title == Title);
        //}

    }
}
