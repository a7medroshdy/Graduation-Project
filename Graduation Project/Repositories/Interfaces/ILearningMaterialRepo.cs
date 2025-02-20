using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface ILearningMaterialRepo : IRepository<LearningMaterial>
    {
        public List<LearningMaterial> GetByCourseName(string courseName);

    }
}
