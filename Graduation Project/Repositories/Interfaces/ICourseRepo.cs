using Graduation_Project.Models;

namespace Graduation_Project.Repositories.Interfaces
{
    public interface ICourseRepo : IRepository<Course>
    {
        
        public Course GetByName(string CourseName);

    }
}
