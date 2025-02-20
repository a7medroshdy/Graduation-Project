using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class EnrollmentRepo: Repository<Enrollment> , IEnrollmentRepo
    {
        private readonly ApplicationDBContext _context;
        public EnrollmentRepo(ApplicationDBContext context) : base(context)
        {
            
        }

        
        public Enrollment GetByCourseIdAndStudentId(int CourseId,string StudentId)
        {
            return _context.Enrollments.FirstOrDefault(e => e.StudentID == StudentId && e.CourseID == CourseId);
        }

        public List<Course> GetByStudentId(string StudentId)
        {
            return _context.Enrollments.Where(e=>e.StudentID==StudentId).Select(e=>e.Course).ToList();
        }
       
        public bool IsStudentEnrolledInCourse(int CourseId, string StudentId)
        {
            return _context.Enrollments.Any(e=>e.CourseID==CourseId && e.StudentID==StudentId);   
        }
    }
}
