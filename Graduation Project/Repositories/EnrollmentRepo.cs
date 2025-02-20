using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;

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

        public List<Course> GetByStudentID(string StudentID)
        {
            return _context.Enrollments.Where(e => e.StudentID == StudentID).Select(e => e.Course).ToList();
        }

        public bool IsStudentEnrolledInCourse(int ID, string StudentID)
        {
            return _context.Enrollments.Any(e => e.ID == ID && e.StudentID == StudentID);
        }

        public void Add(Enrollment e)
        {
            _context.Enrollments.Add(e);
        }

        public void Delete(int id)
        {
            Enrollment e = _context.Enrollments.FirstOrDefault(en => en.ID == id);
            _context.Enrollments.Remove(e);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
