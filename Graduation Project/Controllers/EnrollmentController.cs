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
        ILearningMaterialRepo lessonRepo;
        ICourseRepo CourseRepo;
        ApplicationDBContext context;
        IEnrollmentRepo enrollmentRepo;
        UserManager<ApplicationUser> userManager;
        public EnrollmentController(IEnrollmentRepo enrollmentRepo ,ApplicationDBContext context , 
            UserManager<ApplicationUser> userManager, ILearningMaterialRepo lessonRepo , ICourseRepo courseRepo)
        {
            this.context = context;
            this.lessonRepo = lessonRepo;
            this.CourseRepo = courseRepo;
            this.userManager = userManager;
            this.enrollmentRepo = enrollmentRepo;
        }


        [AllowAnonymous]
        public IActionResult Enrollment(int CourseId)
        {
            return View("Enrollment", CourseId);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEnrollment(int CourseId, string StudentEmail)
        {
            var user = await userManager.FindByEmailAsync(StudentEmail);

            if (user == null)
            {
                TempData["Message"] = "This student is not exist."; 
                return View("Enrollment", CourseId);
            }

            var isStudent = await userManager.IsInRoleAsync(user, "Student");

            if (!isStudent)
            {
                TempData["Message"] = "This user is not a student.";
                return View("Enrollment", CourseId);
            }

            if (enrollmentRepo.IsStudentEnrolledInCourse(CourseId, user.Id))
            {
                ModelState.AddModelError("", "The student is already enrolled in this course.");
                return View("Enrollment", CourseId);
            }

            Enrollment newEnrollment = new Enrollment()
            {
                CourseID = CourseId,
                StudentID = user.Id
            };

            enrollmentRepo.Add(newEnrollment);
            enrollmentRepo.Save();
            return RedirectToAction("DisplayEnrolledCourses");
        }


        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DisplayEnrolledCourses()
        {
            var user = await userManager.GetUserAsync(User);
            var Courses = enrollmentRepo.GetByStudentId(user.Id);

            List<EnrolledCoursesViewModel> enrolledCourses = new List<EnrolledCoursesViewModel>();

            foreach (var course in Courses)
            {
                EnrolledCoursesViewModel model = new EnrolledCoursesViewModel()
                {
                    Title = course.Title,
                    CourseId = course.CourseID,
                    Description = course.Description,
                    TeacherEmail = course.InstructorEmail,
                };

                //var enrollment = enrollmentRepo.GetByCourseIdAndStudentId(course.CourseId, user.Id);
                //var completedLessons = enrollment.CompletedLessons;
                var completedLessons = context.CompletedMaterials.Where(cl=> cl.CourseName == course.Title && cl.StudentID == user.Id).Count();
                var TotalLessons = lessonRepo.GetByCourseName(course.Title).Count;

                model.Progress = (TotalLessons > 0) ? ((double)completedLessons / TotalLessons) * 100.0 : 0;
                enrolledCourses.Add(model);
            }
            return View("DisplayEnrolledCourses", enrolledCourses);
        }


        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DeleteEnrollment(int CourseId)
        {
            var user = await userManager.GetUserAsync(User);
            var enrollment = enrollmentRepo.GetByCourseIdAndStudentId(CourseId, user.Id);

            enrollmentRepo.Delete(enrollment.ID);
            enrollmentRepo.Save();

            var course = CourseRepo.GetById(CourseId);
            var courseLessons = lessonRepo.GetByCourseName(course.Title);

            var completedLessons = context.CompletedMaterials
                                  .Where(cl => courseLessons.Select(l => l.MaterialID).Contains(cl.MaterialID)
                                           && cl.StudentID == user.Id);

            context.CompletedMaterials.RemoveRange(completedLessons);
            await context.SaveChangesAsync();

            TempData["Message"] = "Enrollment is deleted successfully.";
            return RedirectToAction("DisplayEnrolledCourses");
        }
    }
}
