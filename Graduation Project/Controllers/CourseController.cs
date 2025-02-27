using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels.Course;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Graduation_Project.Controllers
{
    public class CourseController : Controller
    {
        private readonly ITrackRepo _trackRepo;
        private readonly ICourseRepo _courseRepo;
        private readonly ICourseTrackRepo _courseTrackRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public CourseController(ICourseRepo courseRepo, ITrackRepo trackRepo , ICourseTrackRepo courseTrackRepo ,
            UserManager<ApplicationUser> userManager)
        {
            _trackRepo = trackRepo;
            _courseRepo = courseRepo;
            _userManager = userManager;
            _courseTrackRepo = courseTrackRepo;
        }

        [AllowAnonymous]
        public async Task<IActionResult> ShowAll()
        {
            return View("ShowAll", await _courseRepo.GetAllAsync());
        }

        public async Task<IActionResult> ShowByTrackID(int TrackID)
        {
            var courses = await _courseRepo.GetByTrackIdAsync(TrackID);
            return View("ShowByTrackID",courses);
        }

        public async Task<IActionResult> Add()
        {
            var viewModel = new CourseViewModel()
            {
                AvailableTracks = await _trackRepo.GetAllAsync()
            };
            return View("Add" , viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> SaveAdd(AddCourseViewModel obj)
        {
            if (ModelState.IsValid)
            {
                var courseExist = courseRepo.GetByName(obj.Title);

                if (courseExist != null)
                {
                    ModelState.AddModelError("Title", "A course with this title already exists.");
                    viewModel.AvailableTracks = await _trackRepo.GetAllAsync();
                    return View("Add", viewModel);
                }

                var teacherExist = await userManager.IsInRoleAsync(user, "Instructor");

                if (teacherExist)
                {
                    Course course = new Course()
                    {
                        Title = obj.Title,
                        Description = obj.Description,
                        InstructorID = user.Id,
                        DifficultyLevel = obj.DifficultyLevel,
                    };

                    await courseRepo.CreateAsync(course);
                    return RedirectToAction("ShowAll");
                }
                ModelState.AddModelError("InstructorEmail", "This user is not an Instructor.");
            }


        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int Id)
        {
            Course course = await _courseRepo.GetByIdWithCoursesAsync(Id);

            var viewModel = new CourseViewModel()
            {
                ID = Id,
                Title = course.Title,
                Description = course.Description,
                DifficultyLevel = course.DifficultyLevel,
                AvailableTracks = await _trackRepo.GetAllAsync(),
                SelectedTrackIds = course.CourseTracks?.Select(ct => ct.TrackID).ToList() ?? new List<int>()
            };

            return View("Edit", viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveEdit(CourseViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                Course courseExist = await _courseRepo.GetByNameAsync(viewModel.Title , "Title");

                if (courseExist != null && courseExist.ID != viewModel.ID)
                {
                    ModelState.AddModelError("Title", "A course with this title already exists.");
                    viewModel.AvailableTracks = await _trackRepo.GetAllAsync();
                    return View("Edit", viewModel);
                }

                bool teacherExist = await userManager.IsInRoleAsync(user, "Instructor");

                if (teacherExist)
                {
                    Course course = await courseRepo.GetByIdAsync(ID);

                    course.Title = obj.Title;
                    course.Description = obj.Description;
                    course.DifficultyLevel = obj.DifficultyLevel;

                await _courseRepo.UpdateAsync(course);
                return RedirectToAction("ShowAll");
               
            }

            viewModel.AvailableTracks = await _trackRepo.GetAllAsync();
            return View("Edit", viewModel);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Delete(int ID)
        {
            return View("Delete", await _courseRepo.GetByIdAsync(ID));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveDelete(int ID)
        {
            Course course = await _courseRepo.GetByIdAsync(ID);
            await _courseRepo.DeleteAsync(course);
            await _courseTrackRepo.RemoveByCourseIdAsync(ID);
            return RedirectToAction("ShowAll");
        }
    }
}
