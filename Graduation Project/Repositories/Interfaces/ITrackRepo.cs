using Graduation_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface ITrackRepo : IRepository<Track>
    {
        public Task<IEnumerable<Track>> GetAllWithCoursesAsync();
        public Task<Track> GetByIdWithCoursesAsync(int id);

    }
}
