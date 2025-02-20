using Graduation_Project.Data;
using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IEnrollmentRepo : IRepository<Enrollment>
    {
        public bool IsStudentEnrolledInCourse(int CourseId, string StudentId);
        public Enrollment GetByCourseIdAndStudentId(int CourseId, string StudentId);
        public List<Course> GetByStudentId(string StudentId);

    }
}
