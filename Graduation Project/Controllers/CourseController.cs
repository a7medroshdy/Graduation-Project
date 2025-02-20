using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Graduation_Project.Controllers
{
    public class CourseController : Controller
    {
        ICourseRepo courseRepo;
        ApplicationDBContext context;
        UserManager<ApplicationUser> userManager;

        public CourseController(ICourseRepo courseRepo, UserManager<ApplicationUser> userManager,
            ApplicationDBContext context)
        {
            this.context = context;
            this.courseRepo = courseRepo;
            this.userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> ShowAll()
        {
            return View("ShowAll", await courseRepo.GetAllAsync());
        }

        [Authorize(Roles = "Admin,Instructor")]
        public IActionResult Add()
        {
            return View("Add");
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> SaveAdd(AddCourseViewModel obj)
        {
            var user = await userManager.GetUserAsync(User);
            if (ModelState.IsValid)
            {
                var courseExist = courseRepo.GetByName(obj.Title);

                if (courseExist != null)
                {
                    ModelState.AddModelError("Title", "There is a course with this title.");
                    return View("Add", obj);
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
                        TrackName = obj.TrackName,
                    };

                    await courseRepo.CreateAsync(course);
                    return RedirectToAction("ShowAll");
                }
                ModelState.AddModelError("InstructorEmail", "This user is not an Instructor.");
            }

            return View("Add", obj);
        }

        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.ID = id;
            Course courseFromDB = await courseRepo.GetByIdAsync(id);

            var obj = new AddCourseViewModel()
            {
                Title = courseFromDB.Title,
                Description = courseFromDB.Description,
                DifficultyLevel = courseFromDB.DifficultyLevel,
                TrackName = courseFromDB.TrackName
            };

            return View("Edit", obj);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveEdit(AddCourseViewModel obj, int ID)
        {
            var user = await userManager.GetUserAsync(User);

            if (ModelState.IsValid)
            {
                Course courseExist = await courseRepo.GetByName(obj.Title);

                if (courseExist != null && courseExist.ID != ID)
                {
                    ModelState.AddModelError("Title", "There is a course with this title.");
                    return View("Add", obj);
                }

                bool teacherExist = await userManager.IsInRoleAsync(user, "Instructor");

                if (teacherExist)
                {
                    Course course = await courseRepo.GetByIdAsync(ID);

                    course.Title = obj.Title;
                    course.Description = obj.Description;
                    course.DifficultyLevel = obj.DifficultyLevel;
                    course.TrackName = obj.TrackName;

                    await courseRepo.SaveAsync();
                    return RedirectToAction("ShowAll");
                }

                ModelState.AddModelError("InstructorEmail", "This user is not an Instructor.");
                return View("Edit", obj);
            }

            return View("Edit", obj);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Delete(int id)
        {
            ViewBag.ID = id;
            return View("Delete", await courseRepo.GetByIdAsync(id));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveDelete(int id)
        {
            Course course = await courseRepo.GetByIdAsync(id);
            await courseRepo.DeleteAsync(course);
            await courseRepo.SaveAsync();
            return RedirectToAction("ShowAll");
        }
    }
}
