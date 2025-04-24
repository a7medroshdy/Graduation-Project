using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Graduation_Project.Repositories
{
    public class EnrollmentRepo : Repository<Enrollment>, IEnrollmentRepo
    {
        private readonly ApplicationDBContext _context;
        public EnrollmentRepo(ApplicationDBContext context) : base(context)
        {
            _context = context;
        }

        public Enrollment GetByIDAndStudentID(int ID, string StudentID)
        {
            return _context.Enrollments.FirstOrDefault(e => e.StudentID == StudentID && e.ID == ID);
        }

        public async Task<List<Course>?> GetCoursesByStudentID(string StudentID) {
            return await _context.Enrollments.Where(e => e.StudentID == StudentID)
                        .Select(e => e.Course)
                        .ToListAsync();
        }

        public async Task<List<Enrollment>?> GetByStudentIDAsync(string StudentID)
        {
            return await _context.Enrollments.Where(e => e.StudentID == StudentID).ToListAsync();
        }

        public bool IsStudentEnrolledInCourse(int ID, string StudentID)
        {
            return _context.Enrollments.Any(e => e.ID == ID && e.StudentID == StudentID);
        }

        public async Task<List<Enrollment>> GetByCourseIDAsync(int ID) {
            return await _context.Enrollments.Where(e => e.CourseID == ID).ToListAsync();
        }
    }
}
