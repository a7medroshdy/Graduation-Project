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
<<<<<<< HEAD
        [Authorize(Roles = "Admin,Instructor")] 
        public async Task<IActionResult> SaveAdd(CourseViewModel viewModel)
=======
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveAdd(AddCourseViewModel obj)
>>>>>>> 5b3253132e602440f4c84a9cd558bcba751c3e9f
        {
            if (ModelState.IsValid)
            {
<<<<<<< HEAD
                var courseExist = await _courseRepo.GetByNameAsync(viewModel.Title , "Title");
=======
                Course? courseExist = await courseRepo.GetByName(obj.Title);
>>>>>>> 5b3253132e602440f4c84a9cd558bcba751c3e9f

                if (courseExist != null)
                {
                    ModelState.AddModelError("Title", "A course with this title already exists.");
                    viewModel.AvailableTracks = await _trackRepo.GetAllAsync();
                    return View("Add", viewModel);
                }
                
                var user = await _userManager.GetUserAsync(User);

<<<<<<< HEAD
                Course course = new Course()
=======
                var InstructorExist = await userManager.IsInRoleAsync(user, "Instructor");

                if (InstructorExist)
>>>>>>> 5b3253132e602440f4c84a9cd558bcba751c3e9f
                {
                    InstructorID = user.Id,
                    Title = viewModel.Title,
                    Description = viewModel.Description,
                    DifficultyLevel = viewModel.DifficultyLevel,
                };
                
                await _courseRepo.CreateAsync(course);

                foreach (var id in viewModel.SelectedTrackIds)
                {
                    CourseTrack courseTrack = new CourseTrack()
                    {
                        CourseID = course.ID,
                        TrackID = id,
                    };

                    await _courseTrackRepo.CreateAsync(courseTrack);
                }

                return RedirectToAction("ShowAll");
            }

            viewModel.AvailableTracks = await _trackRepo.GetAllAsync();
            return View("Add", viewModel);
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

<<<<<<< HEAD
                Course course = await _courseRepo.GetByIdAsync(viewModel.ID);

                course.Title = viewModel.Title;
                course.Description = viewModel.Description;
                course.DifficultyLevel = viewModel.DifficultyLevel;

                await _courseTrackRepo.RemoveByCourseIdAsync(course.ID);

                foreach (var id in viewModel.SelectedTrackIds)
=======
                bool InstructorExist = await userManager.IsInRoleAsync(user, "Instructor");

                if (InstructorExist)
>>>>>>> 5b3253132e602440f4c84a9cd558bcba751c3e9f
                {
                    CourseTrack courseTrack = new CourseTrack()
                    {
                        TrackID = id,
                        CourseID = course.ID
                    };
                    await _courseTrackRepo.CreateAsync(courseTrack);
                }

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
