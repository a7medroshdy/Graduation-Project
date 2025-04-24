using Graduation_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface ICourseRepo : IRepository<Course>
    {
        public Task<Course> GetByIdWithTracksAsync(int id);

        public Task<ICollection<Course>> GetAllWithEnrollmentsAsync();
        public Task<ICollection<Course>> GetByTrackIdAsync(int TrackID);
        public Task<Course?> GetWithEnrollments(int ID);
    }
}
