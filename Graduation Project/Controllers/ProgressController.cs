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
            Course course = courseRepo.GetByName(CourseName);
            var user = await userManager.GetUserAsync(User);
            LearningMaterial lesson = lessonRepo.GetById(LessonId);


            CompletedMaterial completedLesson = new CompletedMaterial()
            {
                StudentID = user.Id,
                MaterialID = lesson.MaterialID,
                CourseName = CourseName,
                //CourseId = course.CourseId
            };

            await context.CompletedMaterials.AddAsync(completedLesson);
            await context.SaveChangesAsync();
            enrollmentRepo.Save();
            
            return RedirectToAction("ShowAll", "Lesson", new {CourseName = CourseName}) ;
        }
    }
}
