using Graduation_Project.Data;
using Graduation_Project.Models;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Graduation_Project.Controllers
{
    public class LessonController : Controller
    {
        ILearningMaterialRepo repo;
        ICourseRepo courseRepo;
        ApplicationDBContext context;
        IEnrollmentRepo enrollmentRepo;
        UserManager<ApplicationUser> userManager;

        public LessonController(ILearningMaterialRepo repo , ICourseRepo courseRepo , UserManager<ApplicationUser> userManager ,
               IEnrollmentRepo enrollmentRepo , ApplicationDBContext context)
        {
            this.repo = repo;
            this.context = context;
            this.courseRepo = courseRepo;
            this.userManager = userManager;
            this.enrollmentRepo = enrollmentRepo;
        }

        [Authorize]
        public async Task<IActionResult> ShowAll(string CourseName)
        {
            var user = await userManager.GetUserAsync(User);

            if(await userManager.IsInRoleAsync(user,"Student"))
            {
                Course course = courseRepo.GetByName(CourseName);
                bool IsEnrolled = enrollmentRepo.IsStudentEnrolledInCourse(course.CourseID,user.Id);

                if (!IsEnrolled)
                {
                    return Forbid();
                }
            }

            List<LearningMaterial> lessons = repo.GetByCourseName(CourseName);

            var CompletedLessons = context.CompletedMaterials.Where(cl=>cl.StudentID==user.Id)
                .Select(cl=>cl.MaterialID).ToList();

            ViewBag.CourseName = CourseName;
            ViewBag.CompletedLessons = CompletedLessons;
            return View("ShowAll", lessons);
        }

        [Authorize(Roles ="Teacher,Admin")]
        public IActionResult Add(string CourseName)
        {
            ViewBag.CourseName = CourseName;    
            return View();
        }

        [HttpPost]
        public IActionResult SaveAdd(AddLearningMaterialViewModel model)
        {
            if (ModelState.IsValid)
            {
                Course course = courseRepo.GetByName(model.CourseName);

                if (course == null)
                {
                    ModelState.AddModelError("CourseName", "There is no course with this title");
                    return View("Add", model);
                }

                LearningMaterial lesson = new LearningMaterial()
                {
                    Title = model.Title,
                    Content = model.Content,
                    CourseID = course.CourseID,
                };

                repo.Add(lesson); 
                repo.Save();
                return RedirectToAction("ShowAll",new { CourseName = model.CourseName });
            }
            return View("Add",model);
        }

        [Authorize(Roles ="Admin,Teacher")]
        public IActionResult Edit(int Id)
        {
            LearningMaterial lesson = repo.GetById(Id);
            string courseName = courseRepo.GetById(lesson.CourseID).Title;

            AddLearningMaterialViewModel model = new AddLearningMaterialViewModel()
            {
                Title = lesson.Title,
                Content = lesson.Content,
                CourseName = courseName
            };

            ViewBag.LessonId=Id;    
            return View("Edit", model);
        }

        [HttpPost]
        public IActionResult SaveEdit(AddLearningMaterialViewModel model , int LessonId)
        {
            if (ModelState.IsValid)
            {
                Course course = courseRepo.GetByName(model.CourseName);

                if (course == null)
                {
                    ModelState.AddModelError("CourseName", "There is no course with this title");
                    return View("Edit", model);
                }

                LearningMaterial lesson = repo.GetById(LessonId);

                lesson.Title = model.Title;
                lesson.Content = model.Content;
                lesson.CourseID = course.CourseID;
                repo.Save();

                return RedirectToAction("ShowAll", new { CourseName = model.CourseName});
            }
            return View("Edit",model);
        }

        [Authorize(Roles ="Teacher,Admin")]
        public IActionResult Delete(int LessonId , string CourseName)
        {
            ViewBag.CourseName = CourseName;
            LearningMaterial lesson = repo.GetById(LessonId);
            return View("Delete",lesson); 
        }

        [HttpPost]
        public IActionResult ConfirmDelete (int LessonId , string CourseName)
        {
            repo.Delete(LessonId);
            repo.Save();
            return RedirectToAction("ShowAll", new { CourseName = CourseName });
        }
    }
}
