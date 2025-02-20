using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

namespace Graduation_Project.Controllers
{
    public class CourseController : Controller
    {
        ICourseRepo courseRepo;
        ApplicationDBContext context;
        UserManager<ApplicationUser> userManager;

        public CourseController(ICourseRepo courseRepo,UserManager<ApplicationUser> userManager,
            ApplicationDBContext context)
        {
            this.context = context;
            this.courseRepo = courseRepo;
            this.userManager = userManager;
        }

        [AllowAnonymous]
        public IActionResult ShowAll()
        {
            return View("ShowAll",courseRepo.GetAll());
        }

        [Authorize(Roles ="Admin,Instructor")]
        public IActionResult Add()
        {
            return View("Add");  
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> SaveAdd(AddCourseViewModel obj)
        {
            if (ModelState.IsValid)
            {
                var userExist = await userManager.FindByEmailAsync(obj.InstructorEmail);

                if (userExist == null)
                {
                    ModelState.AddModelError("InstructorEmail", "This email does not exist.");
                    goto ar7w;
                }

                var courseExist = courseRepo.GetByName(obj.Title);

                if(courseExist != null)
                {
                    ModelState.AddModelError("Title", "There is a course with this title.");
                    return View("Add", obj);
                }
                
                var teacherExist = await userManager.IsInRoleAsync(userExist, "Instructor");

                if (teacherExist)
                {
                    Course course = new Course()
                    {
                        Title = obj.Title,
                        Description = obj.Description,
                        InstructorID = userExist.Id,
                        InstructorEmail = obj.InstructorEmail,
                        DifficultyLevel = obj.DifficultyLevel,  
                        TrackName = obj.TrackName,
                    };

                    courseRepo.Add(course);
                    courseRepo.Save();
                    return RedirectToAction("ShowAll");
                }
                ModelState.AddModelError("InstructorEmail", "This user is not an Instructor.");
            }
            ar7w:
            return View("Add", obj);
        }

        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Edit(int id)
        {
            ViewBag.CourseId = id;
            var courseFromDB = courseRepo.GetById(id);

            var obj = new AddCourseViewModel()
            {
                Title = courseFromDB.Title,
                Description = courseFromDB.Description,
                InstructorEmail = courseFromDB.InstructorEmail,
                DifficultyLevel = courseFromDB.DifficultyLevel,
                TrackName = courseFromDB.TrackName
            };
            return View("Edit",obj);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveEdit(AddCourseViewModel obj,int CourseId)
        {
            if (ModelState.IsValid)
            {
                var userExist = await userManager.FindByEmailAsync(obj.InstructorEmail);

                if (userExist == null)
                {
                    ModelState.AddModelError("InstructorEmail", "This email does not exist.");
                    goto ar7w;
                }

                var courseExist = courseRepo.GetByName(obj.Title);

                if (courseExist != null && courseExist.CourseID != CourseId)
                {
                    ModelState.AddModelError("Title", "There is a course with this title.");
                    return View("Add", obj);
                }

                bool teacherExist = await userManager.IsInRoleAsync(userExist,"Instructor");

                if(teacherExist)
                {
                    var course= courseRepo.GetById(CourseId);
                    
                    course.Title = obj.Title; 
                    course.Description = obj.Description;
                    course.InstructorEmail = obj.InstructorEmail;
                    course.DifficultyLevel = obj.DifficultyLevel;
                    course.TrackName = obj.TrackName;

                    courseRepo.Save();
                    return RedirectToAction("ShowAll");
                }

                ModelState.AddModelError("InstructorEmail", "This user is not an Instructor.");
                ar7w:
                return View("Edit", obj);
            }
            return View("Edit", obj);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public IActionResult Delete(int id)
        {
            ViewBag.CourseId = id;  
            return View("Delete",courseRepo.GetById(id));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public IActionResult SaveDelete(int id)
        {
            courseRepo.Delete(id);
            courseRepo.Save();
            return RedirectToAction("ShowAll");
        }
    }
}
