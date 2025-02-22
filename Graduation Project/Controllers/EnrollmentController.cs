using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Graduation_Project.Controllers
{
    public class EnrollmentController : Controller
    {
        readonly ApplicationDBContext context;
        readonly UserManager<ApplicationUser> userManager;

        readonly ICourseRepo CourseRepo;
        readonly IEnrollmentRepo enrollmentRepo;
        readonly ILearningMaterialRepo lessonRepo;

        public EnrollmentController(IEnrollmentRepo enrollmentRepo, ApplicationDBContext context,
            UserManager<ApplicationUser> userManager, ILearningMaterialRepo lessonRepo, ICourseRepo courseRepo)
        {
            this.context = context;
            this.lessonRepo = lessonRepo;
            this.CourseRepo = courseRepo;
            this.userManager = userManager;
            this.enrollmentRepo = enrollmentRepo;
        }

        [AllowAnonymous]
        public IActionResult Enrollment(int ID)
        {
            return View("Enrollment", ID);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEnrollment(int id, string StudentEmail)
        {
            var user = await userManager.FindByEmailAsync(StudentEmail);

            if (user == null)
            {
                TempData["Message"] = "This student is not exist.";
                return View("Enrollment", id);
            }

            var isStudent = await userManager.IsInRoleAsync(user, "Student");

            if (!isStudent)
            {
                TempData["Message"] = "This user is not a student.";
                return View("Enrollment", id);
            }

            if (enrollmentRepo.IsStudentEnrolledInCourse(id, user.Id))
            {
                ModelState.AddModelError("", "The student is already enrolled in this course.");
                return View("Enrollment", id);
            }

            Enrollment newEnrollment = new Enrollment()
            {
                ID = id,
                StudentID = user.Id
            };

            await enrollmentRepo.CreateAsync(newEnrollment);
            await enrollmentRepo.SaveAsync();
            return RedirectToAction("DisplayEnrolledCourses");
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DisplayEnrolledCourses()
        {
            var user = await userManager.GetUserAsync(User);
            var Courses = enrollmentRepo.GetByStudentID(user.Id);

            List<EnrolledCoursesViewModel> enrolledCourses = new List<EnrolledCoursesViewModel>();

            foreach (var course in Courses)
            {
                EnrolledCoursesViewModel model = new EnrolledCoursesViewModel()
                {
                    ID = course.ID,
                    Title = course.Title,
                    Description = course.Description,
                };

                var enrollment = enrollmentRepo.GetByIDAndStudentID(course.ID, user.Id);
                //var completedLessons = enrollment.CompletedLessons;
                var completedLessons = context.CompletedMaterials.Where(cm => cm.EnrollmentID == enrollment.ID).Count();
                var TotalLessons = (await lessonRepo.GetByCourseName(course.Title)).Count;

                model.Progress = (TotalLessons > 0) ? ((double)completedLessons / TotalLessons) * 100.0 : 0;
                enrolledCourses.Add(model);
            }
            return View("DisplayEnrolledCourses", enrolledCourses);
        }


        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var user = await userManager.GetUserAsync(User);
            var enrollment = enrollmentRepo.GetByIDAndStudentID(id, user.Id);

            await enrollmentRepo.DeleteAsync(enrollment);
            await enrollmentRepo.SaveAsync();

            Course course = await CourseRepo.GetByIdAsync(id);
            var courseLessons = await lessonRepo.GetByCourseName(course.Title);

            var completedMaterials = context.CompletedMaterials
                .Where(cm => cm.EnrollmentID == enrollment.ID &&
                    courseLessons.Select(l => l.ID).Contains(cm.MaterialID));

            context.CompletedMaterials.RemoveRange(completedMaterials);
            await context.SaveChangesAsync();


            TempData["Message"] = "Enrollment is deleted successfully.";
            return RedirectToAction("DisplayEnrolledCourses");
        }
    }
}
