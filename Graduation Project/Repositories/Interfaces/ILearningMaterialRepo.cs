using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface ILearningMaterialRepo : IRepository<LearningMaterial>
    {
        public LearningMaterial GetById(int id);
        public void Add(LearningMaterial lm);
        public void Delete(int id);
        public void Save();
        public Task<List<LearningMaterial>> GetByCourseName(string courseName);
    }
}
