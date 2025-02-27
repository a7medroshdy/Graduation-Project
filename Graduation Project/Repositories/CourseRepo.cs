using Graduation_Project.Data;
using Graduation_Project.Models;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class CourseRepo : Repository<Course>, ICourseRepo
    {
        public CourseRepo(ApplicationDBContext context) : base(context) { }

        public async Task<Course> GetByIdWithCoursesAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.CourseTracks) 
                .FirstOrDefaultAsync(c => c.ID == id);
        }

        public async Task<ICollection<Course>> GetByTrackIdAsync(int TrackID)
        {
            return await _context.Courses
                        .Where(c => c.CourseTracks.Any(ct => ct.TrackID == TrackID))
                        .ToListAsync();
        }


    }
}
