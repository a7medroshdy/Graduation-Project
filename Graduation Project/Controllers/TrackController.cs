using Graduation_Project.Models;
using Graduation_Project.Repositories;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduation_Project.Controllers
{
    public class TrackController : Controller
    {

        private readonly ITrackRepo _trackRepo;

        public TrackController(ITrackRepo trackRepo)
        {
            _trackRepo = trackRepo;
        }

        public async Task<IActionResult> ShowAll()
        {
            return View("ShowAll" , await _trackRepo.GetAllWithCoursesAsync());
        }

        public IActionResult Add()
        {
            return View("Add");
        }

        [HttpPost]
        [Authorize(Roles ="Admin")]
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
                };

                await _trackRepo.CreateAsync(newTrack);
                return RedirectToAction("ShowAll");
            }
            return View("Add",viewModel);
        }

        public async Task<IActionResult> Edit (int Id)
        {
            Track track = await _trackRepo.GetByIdAsync(Id);

            TrackViewModel viewModel = new TrackViewModel()
            {
                ID = track.ID,
                Name = track.Name,
            };

            return View("Edit" , viewModel);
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
                    return View("Edit",viewModel);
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
    }
}
