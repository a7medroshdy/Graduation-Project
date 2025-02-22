using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface ILearningMaterialRepo : IRepository<LearningMaterial>
    {
        public LearningMaterial GetById(int id);
        public Task<List<LearningMaterial>> GetByCourseName(string courseName);
    }
}
