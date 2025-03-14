using Graduation_Project.Models;
using Graduation_Project.Repositories;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Graduation_Project.Controllers
{
    public class TrackController : Controller
    {
        private readonly ITrackRepo _trackRepo;
        private readonly IEnrollmentRepo _enRepo;

        public TrackController(ITrackRepo trackRepo, IEnrollmentRepo enRepo)
        {
            _trackRepo = trackRepo;
            _enRepo = enRepo;
        }

        public async Task<IActionResult> ShowAll()
        {
            List<TrackViewModel> obj = new List<TrackViewModel>();
            foreach (var track in await _trackRepo.GetAllWithCoursesAsync())
            {
                int sCount = 0;
                foreach (var course in track.Courses)
                {
                    sCount += (await _enRepo.GetByCourseIDAsync(course.ID)).Count();
                }

                obj.Add(new TrackViewModel
                {
                    ID = track.ID,
                    Name = track.Name,
                    Description = track.Description,
                    ImageURL = track.ImageURL,
                    StudentCount = sCount,
                    CourseCount = track.Courses.Count()
                }
                );
            }

            return View("ShowAll", obj);
        }

        public IActionResult Add()
        {
            return View("Add");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SaveAdd(TrackViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                Track trackExist = await _trackRepo.GetByNameAsync(viewModel.Name);

                if (trackExist != null)
                {
                    ModelState.AddModelError("Name", "A track with this name already exists.");
                    return View("Add", viewModel);
                }

                Track newTrack = new Track()
                {
                    Name = viewModel.Name,
                    Description = viewModel.Description,
                    ImageURL = viewModel.ImageURL
                };

                await _trackRepo.CreateAsync(newTrack);
                return RedirectToAction("ShowAll");
            }
            return View("Add", viewModel);
        }

        public async Task<IActionResult> Edit(int Id)
        {
            Track track = await _trackRepo.GetByIdAsync(Id);

            TrackViewModel viewModel = new TrackViewModel()
            {
                ID = track.ID,
                Name = track.Name,
                Description = track.Description,
                ImageURL = track.ImageURL
            };

            return View("Edit", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEdit(TrackViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var trackExist = await _trackRepo.GetByNameAsync(viewModel.Name);

                if (trackExist != null && trackExist.ID != viewModel.ID)
                {
                    ModelState.AddModelError("Name", "A track with this name already exists.");
                    return View("Edit", viewModel);
                }

                var track = await _trackRepo.GetByIdAsync(viewModel.ID);
                track.Name = viewModel.Name;
                await _trackRepo.UpdateAsync(track);
                return RedirectToAction("ShowAll");
            }

            return View("Edit", viewModel);
        }

        public async Task<IActionResult> Delete(int Id)
        {
            var track = await _trackRepo.GetByIdWithCoursesAsync(Id);
            return View("Delete", track);
        }

        [HttpPost]
        public async Task<IActionResult> SaveDelete(int ID)
        {
            var track = await _trackRepo.GetByIdAsync(ID);
            await _trackRepo.DeleteAsync(track);
            return RedirectToAction("ShowAll");
        }

        public async Task<IActionResult> Courses(int ID)
        {
            List<Course> courses = await _trackRepo.GetCoursesAsync(ID);
            return View("ShowByTrackID", courses);
        }
    }
}
