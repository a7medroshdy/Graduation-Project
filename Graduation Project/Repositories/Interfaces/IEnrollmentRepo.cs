using Graduation_Project.Data;
using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface IEnrollmentRepo : IRepository<Enrollment>
    {
        public Task<List<Enrollment>> GetByCourseIDAsync(int ID);
        public Task<List<Course>?> GetCoursesByStudentID(string StudentID);
        public bool IsStudentEnrolledInCourse(int ID, string StudentID);
        public Enrollment GetByIDAndStudentID(int ID, string StudentID);
        public Task<List<Enrollment>?> GetByStudentIDAsync(string StudentID);
    }
}