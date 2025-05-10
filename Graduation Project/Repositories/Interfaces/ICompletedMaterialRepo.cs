using Graduation_Project.Data;
using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface ICompletedMaterialRepo : IRepository<CompletedMaterial>
    {
        public Task<bool> CheckIfCompletedAsync(int EnrollmentID, int MaterialID);
        Task DeleteByEnrollmentIdAsync(int enrollmentId);
    }
}