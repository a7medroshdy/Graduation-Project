using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Graduation_Project.Data;
using Graduation_Project.Repositories;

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
            Course course = await courseRepo.GetByNameAsync(CourseName);
            LearningMaterial material = await lessonRepo.GetByIdAsync(LessonId);
            Enrollment enrollment = await enrollmentRepo.GetByIdAsync(course.ID);

            CompletedMaterial completedMaterial = new CompletedMaterial()
            {
                EnrollmentID = enrollment.ID,
                MaterialID = material.ID,
            };

            await context.CompletedMaterials.AddAsync(completedMaterial);
            await context.SaveChangesAsync();
            
            return RedirectToAction("ShowAll", "Lesson", new {CourseName = CourseName}) ;
        }
        //private async Task<double> CalculateProgressAsync(int courseId, string userId)
        //{
        //    var materials = await _learningMaterialRepo.GetByCourseIdAsync(courseId);
        //    var completedCount = materials.Count(m => m.CompletedMaterials?.Any(cm => cm.Student.UserId == userId) == true);
        //    var totalCount = materials.Count;
        //    return totalCount > 0 ? (double)completedCount / totalCount * 100.0 : 0;
        //}
    }
}
