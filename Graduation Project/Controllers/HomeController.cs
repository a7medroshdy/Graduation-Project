using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Graduation_Project.ViewModels.Course;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Graduation_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace Graduation_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;
        private readonly ICourseRepo _courseRepo;
        private readonly ITrackRepo _trepo;

        public HomeController(ILogger<HomeController> logger, ICourseRepo courseRepo, ITrackRepo tr, UserManager<ApplicationUser> um)
        {
            _trepo = tr;
            _logger = logger;
            _userManager = um;
            _courseRepo = courseRepo;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepo.GetAllWithEnrollmentsAsync();
            courses = courses.OrderByDescending(c => c.Enrollments?.Count ?? 0).ToList();

            var viewModelCourses = courses.Select(course => new ShowAllCourseViewModel
            {
                Title = course.Title,
                Description = course.Description,
                ImagePath = course.ImagePath,
                InstructorName = course.Instructor?.FullName, // assuming Instructor nav prop is loaded
                Duration = course.Duration,
                DifficultyLevel = course.DifficultyLevel,
                EnrolledCount = course.Enrollments?.Count ?? 0
            }).ToList();

            int TrackCnt = (await _trepo.GetAllAsync()).Count;

            HomeViewModel obj = new HomeViewModel()
            {
                courses = viewModelCourses,
                CourseCount = courses.Count,
                TrackCount = TrackCnt,
                StudentCount = 0
            };

            var allUsers = await _userManager.Users.ToListAsync();
            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Student"))
                {
                    obj.StudentCount++;
                }
            }

            return View(obj);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        /*[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.ID ?? HttpContext.TraceIdentifier });
        }*/
    }
}
