using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Graduation_Project.ViewModels.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Graduation_Project.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ICompletedMaterialRepo compRepo;
        private readonly ICourseMaterialRepo cmRepo;
        private readonly IEnrollmentRepo enRepo;
        private readonly IRecommendationRepo recRepo;
        private readonly ICourseRepo courseRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        public readonly RoleManager<IdentityRole> roleManager;

        public DashboardController(RoleManager<IdentityRole> rm, UserManager<ApplicationUser> userManager, IEnrollmentRepo e, ICourseRepo cr, ICompletedMaterialRepo cmpr, ICourseMaterialRepo cmr, IRecommendationRepo rr)
        {
            roleManager = rm;
            recRepo = rr;
            compRepo = cmpr;
            cmRepo = cmr;
            enRepo = e;
            courseRepo = cr;
            _userManager = userManager;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            DashboardViewModel obj = new DashboardViewModel();
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                TempData["Error"] = "User not found. Please log in.";
                return RedirectToAction("Login", "Account");
            }

            if (User.IsInRole("Student"))
            {
                List<Enrollment>? enrollments = await enRepo.GetByStudentIDAsync(user.Id);
                obj.LastRecommendation = await recRepo.GetLastRecommendationAsync(user.Id);

                if (enrollments != null && enrollments.Count != 0)
                {
                    obj.CoursesProgress = new List<Tuple<ShowAllCourseViewModel, int>>();

                    var enrollmentIds = new List<int>();
                    foreach (var enr in enrollments)
                    {
                        Course course = await courseRepo.GetWithEnrollments(enr.CourseID);
                        if (course == null) continue;

                        List<LearningMaterial>? materials = await cmRepo.GetByCourseIDAsync(course.ID);
                        int total = materials != null ? materials.Count : 0;
                        int completed = 0;

                        if (materials != null)
                        {
                            foreach (var material in materials)
                            {
                                completed += (await compRepo.CheckIfCompletedAsync(enr.ID, material.ID)) ? 1 : 0;
                            }
                        }

                        ShowAllCourseViewModel ViewModel = new ShowAllCourseViewModel()
                        {
                            ID = course.ID,
                            Title = course.Title,
                            Duration = course.Duration,
                            ImagePath = course.ImagePath,
                            Description = course.Description,
                            InstructorName = course.Instructor?.FullName ?? "Unknown",
                            DifficultyLevel = course.DifficultyLevel,
                            EnrolledCount = course.Enrollments?.Count ?? 0
                        };

                        int percentage = total > 0 ? (int)Math.Round((float)completed / total * 100) : 0;
                        obj.CoursesProgress.Add(new Tuple<ShowAllCourseViewModel, int>(ViewModel, percentage));
                        enrollmentIds.Add(enr.ID);
                    }
                    ViewBag.EnrollmentIds = enrollmentIds;
                }

                return View("StudentIndex", obj);
            }

            List<Course> Courses = await courseRepo.GetByInstructorIDAsync(user.Id, true);

            obj.Courses = new List<ShowAllCourseViewModel>();
            if (Courses != null && Courses.Count != 0)
            {
                foreach (var course in Courses)
                {
                    obj.Courses.Add(new ShowAllCourseViewModel()
                    {
                        ID = course.ID,
                        Title = course.Title,
                        Duration = course.Duration,
                        ImagePath = course.ImagePath,
                        Description = course.Description,
                        InstructorName = course.Instructor?.FullName ?? "Unknown",
                        DifficultyLevel = course.DifficultyLevel,
                        EnrolledCount = course.Enrollments?.Count ?? 0
                    });
                }
            }

            return View("InstructorIndex", obj);
        }
    }
}
