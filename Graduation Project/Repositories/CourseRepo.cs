using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class CourseRepo : Repository<Course> , ICourseRepo
    {
        ApplicationDBContext context;

        public CourseRepo(ApplicationDBContext context) : base(context) 
        {
            this.context = context;
        }
        
        public Course GetByName(string CourseName)
        {
            return context.Courses.FirstOrDefault(c=>c.Title == CourseName); 
        }

        
    }
}
