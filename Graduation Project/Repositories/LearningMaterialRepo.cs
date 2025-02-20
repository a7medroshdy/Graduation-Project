using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class LearningMaterialRepo : Repository<LearningMaterial>, ILearningMaterialRepo
    {
        ApplicationDBContext _context;
        ICourseRepo courseRepo;

        public LearningMaterialRepo(ApplicationDBContext context, ICourseRepo courseRepo) : base(context)
        {
            _context = context;
            this.courseRepo = courseRepo;
        }

        public async Task<List<LearningMaterial>> GetByCourseName(string courseName)
        {
            Course course = await courseRepo.GetByName(courseName);
            return _context.LearningMaterials.Where(l => l.ID == course.ID).ToList();
        }

        public LearningMaterial GetById(int id)
        {
            return _context.LearningMaterials.FirstOrDefault(l => l.ID == id);
        }

        public void Add(LearningMaterial lm)
        {
            _context.LearningMaterials.Add(lm);
        }

        public void Delete(int id)
        {
            LearningMaterial lm = _context.LearningMaterials.FirstOrDefault(l => l.ID == id);
            _context.LearningMaterials.Remove(lm);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
