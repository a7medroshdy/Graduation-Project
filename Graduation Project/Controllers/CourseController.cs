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
        private readonly IEnrollmentRepo _enrollmentRepo;
        private readonly ICourseTrackRepo _courseTrackRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public CourseController(ICourseRepo courseRepo,IEnrollmentRepo enrollmentRepo , ITrackRepo trackRepo, ICourseTrackRepo courseTrackRepo,
            UserManager<ApplicationUser> userManager)
        {
            _trackRepo = trackRepo;
            _courseRepo = courseRepo;
            _userManager = userManager;
            _enrollmentRepo = enrollmentRepo;
            _courseTrackRepo = courseTrackRepo;
        }

        [AllowAnonymous]
        public async Task<IActionResult> ShowAll()
        {
            var obj = new List<ShowAllCourseViewModel>();
            
            foreach(var course in await _courseRepo.GetAllWithEnrollmentsAsync())
            {
                var Instructor = await _userManager.FindByIdAsync(course.InstructorID);


                obj.Add(new ShowAllCourseViewModel
                {
                    Title = course.Title,
                    Duration = course.Duration,
                    ImagePath = course.ImagePath,
                    Description = course.Description,
                    InstructorName = Instructor.FullName,
                    DifficultyLevel = course.DifficultyLevel,
                    EnrolledCount = course.Enrollments.Count
                }
                );

            }
            return View("ShowAll", obj);
        }

        public async Task<IActionResult> ShowByTrackID(int TrackID)
        {
            var obj = new List<ShowAllCourseViewModel>();

            foreach (var course in await _courseRepo.GetByTrackIdAsync(TrackID))
            {
                var Instructor = await _userManager.FindByIdAsync(course.InstructorID);


                obj.Add(new ShowAllCourseViewModel
                {
                    Title = course.Title,
                    Duration = course.Duration,
                    ImagePath = course.ImagePath,
                    Description = course.Description,
                    InstructorName = Instructor.FullName,
                    DifficultyLevel = course.DifficultyLevel,
                    EnrolledCount = course.Enrollments.Count
                }
                );
            }
            var track = await _trackRepo.GetByIdAsync( TrackID );
            ViewBag.trackname = track.Name;
            return View("ShowByTrackID", obj);
        }

        public async Task<IActionResult> Add()
        {
            var viewModel = new CourseFormViewModel()
            {
                AvailableTracks = await _trackRepo.GetAllAsync()
            };
            return View("Add", viewModel);
        }


        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveAdd(CourseFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var courseExist = await _courseRepo.GetByNameAsync(viewModel.Title, "Title");

                if (courseExist != null)
                {
                    ModelState.AddModelError("Title", "A course with this title already exists.");
                    viewModel.AvailableTracks = await _trackRepo.GetAllAsync();
                    return View("Add", viewModel);
                }

                var user = await _userManager.GetUserAsync(User);

                // Handle image saving
                string uniqueFileName = null;

                if (viewModel.CourseImageFile != null && viewModel.CourseImageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "courses");
                    
                    Directory.CreateDirectory(uploadsFolder); // ensure the folder exists

                    var fileExtension = Path.GetExtension(viewModel.CourseImageFile.FileName);
                    
                    uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                    
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.CourseImageFile.CopyToAsync(stream);
                    }
                }

                Course course = new Course()
                {
                    InstructorID = user.Id,
                    Title = viewModel.Title,
                    Description = viewModel.Description,
                    DifficultyLevel = viewModel.DifficultyLevel,
                    Duration = viewModel.Duration,
                    ImagePath = $"/images/courses/{uniqueFileName}" // Save path relative to wwwroot
                };

                await _courseRepo.CreateAsync(course);

                foreach (var id in viewModel.SelectedTrackIds)
                {
                    CourseTrack courseTrack = new CourseTrack()
                    {
                        TrackID = id,
                        CourseID = course.ID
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
            Course course = await _courseRepo.GetByIdWithTracksAsync(Id);

            var viewModel = new CourseFormViewModel()
            {
                ID = Id,
                Title = course.Title,
                Description = course.Description,
                DifficultyLevel = course.DifficultyLevel,
                AvailableTracks = await _trackRepo.GetAllAsync(),
                SelectedTrackIds = course.CourseTracks?.Select(t => t.ID).ToList() ?? new List<int>()
            };

            return View("Edit", viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveEdit(CourseFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                Course courseExist = await _courseRepo.GetByNameAsync(viewModel.Title, "Title");

                if (courseExist != null && courseExist.ID != viewModel.ID)
                {
                    ModelState.AddModelError("Title", "A course with this title already exists.");
                    viewModel.AvailableTracks = await _trackRepo.GetAllAsync();
                    return View("Edit", viewModel);
                }

                Course course = await _courseRepo.GetByIdAsync(viewModel.ID);

                course.Title = viewModel.Title;
                course.Description = viewModel.Description;
                course.DifficultyLevel = viewModel.DifficultyLevel;

                await _courseTrackRepo.RemoveByCourseIdAsync(course.ID);

                foreach (var id in viewModel.SelectedTrackIds)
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
