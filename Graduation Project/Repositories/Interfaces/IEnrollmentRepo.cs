using Graduation_Project.Data;
using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IEnrollmentRepo : IRepository<Enrollment>
    {
        public bool IsStudentEnrolledInCourse(int ID, string StudentID);
        public Enrollment GetByIDAndStudentID(int ID, string StudentID);
        public List<Course> GetByStudentID(string StudentID);
    }
}
