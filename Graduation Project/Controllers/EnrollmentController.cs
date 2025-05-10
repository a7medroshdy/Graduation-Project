using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Graduation_Project.Controllers
{
    public class EnrollmentController : Controller
    {
        
        readonly UserManager<ApplicationUser> _userManager;
        readonly ICourseRepo _courseRepo;
        readonly IEnrollmentRepo _enrollmentRepo;
        readonly ILearningMaterialRepo _learningMaterialRepo;
        readonly ICompletedMaterialRepo _completedMaterialRepo;

        public EnrollmentController(IEnrollmentRepo enrollmentRepo, UserManager<ApplicationUser> userManager, 
            ILearningMaterialRepo learningMaterialRepo, ICourseRepo courseRepo, ICompletedMaterialRepo completedMaterialRepo)
        {
            _courseRepo = courseRepo;
            _userManager = userManager;
            _enrollmentRepo = enrollmentRepo;
            _learningMaterialRepo = learningMaterialRepo;
            _completedMaterialRepo = completedMaterialRepo;
        }


        //[Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var student = await _userManager.GetUserAsync(User);

            var success = await _enrollmentRepo.EnrollStudentAsync(student.Id, courseId);

            if (!success)
            {
                TempData["Error"] = "You are already enrolled in this course.";
                return RedirectToAction("Details", "Course" , new { id = courseId });
            }

            TempData["Success"] = "Successfully enrolled in the course!";
            return RedirectToAction("Details","Course" , new {id=courseId});
        }


        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DisplayEnrolledCourses()
        {
            var user = await _userManager.GetUserAsync(User);
            var enrollments = await _enrollmentRepo.GetEnrollmentsWithCoursesAndMaterialsAsync(user.Id);
            var enrolledCourses = new List<EnrolledCoursesViewModel>();

            foreach (var enrollment in enrollments)
            {
                var course = enrollment.Course;
                var completedLessons = enrollment.CompletedMaterials?.Count() ?? 0;
                var totalLessons = course.CourseMaterials?.Count ?? 0;

                enrolledCourses.Add(new EnrolledCoursesViewModel
                {
                    CourseId = course.ID,
                    Title = course.Title,
                    ImageUrl = course.ImagePath,
                    DifficultyLevel = course.DifficultyLevel,
                    Duration = course.Duration,
                    Progress = totalLessons > 0 ? (double)completedLessons / totalLessons * 100.0 : 0
                });
            }

            return View("DisplayEnrolledCourses", enrolledCourses);
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var enrollment = await _enrollmentRepo.GetByIdAsync(id);

            if (enrollment != null)
            {
                await _completedMaterialRepo.DeleteByEnrollmentIdAsync(enrollment.ID);
                await _enrollmentRepo.DeleteAsync(enrollment);
            }

            TempData["Message"] = "Enrollment deleted successfully.";

            return RedirectToAction("Index","Dashboard");
        }

    }
}