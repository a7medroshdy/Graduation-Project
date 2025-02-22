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

        public LessonController(
            ILearningMaterialRepo repo,
            ICourseRepo courseRepo,
            UserManager<ApplicationUser> userManager,
            IEnrollmentRepo enrollmentRepo, ApplicationDBContext context
        )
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

            if (await userManager.IsInRoleAsync(user, "Student"))
            {
                Course course = await courseRepo.GetByName(CourseName);
                bool IsEnrolled = enrollmentRepo.IsStudentEnrolledInCourse(course.ID, user.Id);

                if (!IsEnrolled)
                {
                    return Forbid();
                }

                // Get the student's enrollment in this course
                var enrollment = enrollmentRepo.GetByIDAndStudentID(course.ID, user.Id);
                if (enrollment == null)
                {
                    return Forbid();
                }

                // Get completed materials for this student in the course
                var CompletedLessons = context.CompletedMaterials
                    .Where(cl => cl.EnrollmentID == enrollment.ID)
                    .Select(cl => cl.MaterialID) // Fetch completed material IDs
                    .ToList();

                ViewBag.CompletedLessons = CompletedLessons;
            }

            List<LearningMaterial> lessons = await repo.GetByCourseName(CourseName);

            ViewBag.CourseName = CourseName;
            return View("ShowAll", lessons);
        }


        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Add(string CourseName)
        {
            ViewBag.CourseName = CourseName;
            Course course = await courseRepo.GetByName(CourseName);
            ViewBag.CourseID = course.ID;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SaveAdd(AddLearningMaterialViewModel model , int CourseID)
        {
            if (ModelState.IsValid)
            {
                //Course course = await courseRepo.GetByName(model.CourseName);

                //if (course == null)
                //{
                //    ModelState.AddModelError("CourseName", "There is no course with this title");
                //    return View("Add", model);
                //}

                LearningMaterial lesson = new LearningMaterial()
                {
                    Title = model.Title,
                    Url = model.Url
                };

                await repo.CreateAsync(lesson);
                await repo.SaveAsync();

                Course course = await courseRepo.GetByIdAsync(CourseID);
                return RedirectToAction("ShowAll", new { CourseName = course.Title });
            }
            return View("Add", model);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int Id , int CourseID)
        {
            LearningMaterial lesson = await repo.GetByIdAsync(Id);
            //string courseName = (await courseRepo.GetByIdAsync(lesson.ID)).Title;

            AddLearningMaterialViewModel model = new AddLearningMaterialViewModel()
            {
                Title = lesson.Title,
                Url = lesson.Url,
            };

            ViewBag.CourseID = CourseID;
            ViewBag.LessonId = Id;
            return View("Edit", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEdit(AddLearningMaterialViewModel model, int LessonId , int CourseID)
        {
            if (ModelState.IsValid)
            {
                //Course course = await courseRepo.GetByName(model.CourseName);

                //if (course == null)
                //{
                //    ModelState.AddModelError("CourseName", "There is no course with this title");
                //    return View("Edit", model);
                //}

                LearningMaterial lesson = await repo.GetByIdAsync(LessonId);

                lesson.Title = model.Title;
                lesson.Url = model.Url;
                await repo.SaveAsync();

                Course course = await courseRepo.GetByIdAsync(CourseID);
                return RedirectToAction("ShowAll", new { CourseName = course.Title });
            }
            return View("Edit", model);
        }

        [Authorize(Roles = "Instructor,Admin")]
        public async Task<IActionResult> Delete(int LessonId, string CourseName)
        {
            ViewBag.CourseName = CourseName;
            LearningMaterial lesson = await repo.GetByIdAsync(LessonId);
            return View("Delete", lesson);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmDelete(int LessonId, string CourseName)
        {
            LearningMaterial Lesson = await repo.GetByIdAsync(LessonId);
            await repo.DeleteAsync(Lesson);
            await repo.SaveAsync();
            return RedirectToAction("ShowAll", new { CourseName = CourseName });
        }
    }
}
