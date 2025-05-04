using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels.Course;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Graduation_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICourseRepo _courseRepo;

        public HomeController(ILogger<HomeController> logger , ICourseRepo courseRepo)
        {
            _logger = logger;
            _courseRepo = courseRepo;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepo.GetAllWithEnrollmentsAsync();

            var viewModelCourses = courses.Select(course => new ShowAllCourseViewModel
            {
                Title = course.Title,
                Description = course.Description,
                ImagePath = course.ImagePath,
                InstructorName = course.Instructor?.FullName, // assuming Instructor nav prop is loaded
                Duration = course.Duration,
                DifficultyLevel = course.DifficultyLevel,
                EnrolledCount = course.Enrollments?.Count() ?? 0
            }).ToList();

            return View(viewModelCourses);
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
