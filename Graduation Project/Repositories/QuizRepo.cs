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

        public async Task<Quiz> GetByName(string Title, string CourseName)
        {
            Course course = await courseRepo.GetByName(CourseName);
            return await context.Quizzes.FirstOrDefaultAsync(q => q.Title == Title && q.ID == course.ID);
        }

        public async Task<List<Quiz>> GetByCourseName(string CourseName)
        {
            Course course = await courseRepo.GetByName(CourseName);
            return await context.Quizzes.Where(q => q.ID == course.ID).ToListAsync();
        }

        public Quiz GetById(int id) {
            return context.Quizzes.FirstOrDefault(q => q.ID == id);
        }

        public void Add(Quiz q) {
            context.Quizzes.Add(q);
        }

        public void Delete(int id) {
            Quiz q = GetById(id);
            context.Quizzes.Remove(q);
        }

        public void Save() {
            context.SaveChanges();
        }
    }
}
