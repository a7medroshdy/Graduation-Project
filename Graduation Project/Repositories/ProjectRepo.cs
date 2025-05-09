using Graduation_Project.Data;
using Graduation_Project.Models;
using Microsoft.EntityFrameworkCore;
using Graduation_Project.Repositories.Interfaces;

namespace Graduation_Project.Repositories
{
    public class ProjectRepo : Repository<Project>, IProjectRepo
    {
        ApplicationDBContext context;

        public ProjectRepo(ApplicationDBContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<List<Project>> GetAllByCourseIDAsync(int CourseID)
        {
            return await context.Projects.Where(p => p.CourseID == CourseID).ToListAsync();
        }
    }
}
