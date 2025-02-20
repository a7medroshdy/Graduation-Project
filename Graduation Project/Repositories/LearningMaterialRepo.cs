using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class LearningMaterialRepo : Repository<LearningMaterial> , ILearningMaterialRepo
    
    {
        ApplicationDBContext _context;
        ICourseRepo courseRepo; 

        public LearningMaterialRepo(ApplicationDBContext context, ICourseRepo courseRepo) : base(context) 
        {
            _context = context;
            this.courseRepo = courseRepo;
        }

       
        public List<LearningMaterial> GetByCourseName(string courseName)
        {
            Course course = courseRepo.GetByName(courseName);
            return _context.LearningMaterials.Where(l => l.MaterialID == course.CourseID).ToList(); 
        }

    }
}
