using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Graduation_Project.Data;

namespace Graduation_Project.Controllers
{
    public class ProgressController : Controller
    {
        ICourseRepo courseRepo;
        ILearningMaterialRepo lessonRepo;
        ApplicationDBContext context;
        IEnrollmentRepo enrollmentRepo;
        UserManager<ApplicationUser> userManager; 

        public ProgressController(IEnrollmentRepo enrollmentRepo, ICourseRepo courseRepo , ApplicationDBContext context 
             ,UserManager<ApplicationUser> userManager , ILearningMaterialRepo lessonRepo)
        {
            this.context = context;
            this.lessonRepo = lessonRepo;
            this.courseRepo = courseRepo;
            this.userManager = userManager;
            this.enrollmentRepo = enrollmentRepo;
        }

        public async Task<IActionResult> MarkAsCompleted(string CourseName , int LessonId)
        {
            var user = await userManager.GetUserAsync(User);
            Course course = await courseRepo.GetByName(CourseName);
            LearningMaterial lesson = await lessonRepo.GetByIdAsync(LessonId);
            Enrollment enrollment = enrollmentRepo.GetByIDAndStudentID(course.ID, user.Id);

            CompletedMaterial completedMaterial = new CompletedMaterial()
            {
                
            };

            await context.CompletedMaterials.AddAsync(completedLesson);
            await context.SaveChangesAsync();
            await enrollmentRepo.SaveAsync();
            
            return RedirectToAction("ShowAll", "Lesson", new {CourseName = CourseName}) ;
        }
    }
}
