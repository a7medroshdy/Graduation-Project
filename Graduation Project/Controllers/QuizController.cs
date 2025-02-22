using Graduation_Project.ViewModels;
using Graduation_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Graduation_Project.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Graduation_Project.Controllers
{
    public class QuizController : Controller
    {
        IQuizRepo repo;
        ICourseRepo courseRepo;
        IEnrollmentRepo enrollmentRepo;
        UserManager<ApplicationUser> userManager;

        public QuizController(IQuizRepo repo, ICourseRepo courseRepo , UserManager<ApplicationUser> userManager
            , IEnrollmentRepo enrollmentRepo)
        {
            this.repo = repo;
            this.courseRepo = courseRepo;
            this.userManager = userManager;
            this.enrollmentRepo = enrollmentRepo;
        }

        [Authorize]
        public async Task<IActionResult> ShowAll(string CourseName)
        {
            var user = await userManager.GetUserAsync(User);
            Course course = await courseRepo.GetByName(CourseName);

            if(await userManager.IsInRoleAsync(user,"Student"))
            {
                var enrollment = enrollmentRepo.GetByIDAndStudentID(course.ID, user.Id);

                if (enrollment == null)
                {
                    return Forbid();
                }
            }

            ViewBag.CourseName = CourseName;
            var quizzes = repo.GetByCourseName(CourseName);
            return View("ShowAll",quizzes);
        }

        [Authorize(Roles ="Admin,Teacher")]
        public IActionResult Add(string CourseName)
        {
            AddQuizViewModel model = new AddQuizViewModel();
            model.CourseName = CourseName;
            return View("Add", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAdd(AddQuizViewModel model)
        {
            if (ModelState.IsValid)
            {
                Course course = await courseRepo.GetByName(model.CourseName);

                if (course == null)
                {
                    ModelState.AddModelError("CourseName", "There is no course with this name");
                    return View("Add", model);
                }

                Quiz quiz = await repo.GetByName(model.Title, course.Title);

                if(quiz != null)
                {
                    ModelState.AddModelError("Title", $"There is a quiz with this title for {course.Title} course.");
                    return View("Add", model);
                }

                Quiz newQuiz = new Quiz()
                {
                    Title = model.Title,
                    DifficultyLevel = model.DifficultyLevel,
                    ID = course.ID
                };

                repo.Add(newQuiz);
                repo.Save();
                return RedirectToAction("ShowAll",new {CourseName = model.CourseName});
            }
            return View("Add", model);
        }

        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Edit(int ID , string CourseName)
        {
            Quiz quiz = repo.GetById(ID);

            AddQuizViewModel model = new AddQuizViewModel()
            {
                Title = quiz.Title,
                Description = quiz.Description,
                CourseName = CourseName
            };
            ViewBag.ID = ID;
            return View("Edit", model); 
        }

        [HttpPost]
        public async Task<IActionResult> SaveEdit(AddQuizViewModel model , int ID)
        {
            if (ModelState.IsValid)
            {
                Course course = await courseRepo.GetByName(model.CourseName);

                if (course == null)
                {
                    ModelState.AddModelError("CourseName", "There is no course with this name");
                    return View("Edit", model);
                }

                Quiz quizExist = await repo.GetByName(model.Title, course.Title);

                if (quizExist != null && quizExist.ID != ID)
                {
                    ModelState.AddModelError("Title", $"There is a quiz with this title for {course.Title} course.");
                    return View("Add", model);
                }

                Quiz quiz = repo.GetById(ID);

                quiz.Title = model.Title;
                quiz.Description = model.Description;
                quiz.ID = course.ID;
                repo.Save();
                return RedirectToAction("ShowAll",new {CourseName = model.CourseName});
            }
            return View("Edit", model);
        }

        [Authorize(Roles ="Admin,Teacher")]
        public IActionResult Delete(int ID , string CourseName)
        {
            ViewBag.CourseName=CourseName;
            Quiz quiz = repo.GetById(ID);
            return View("Delete", quiz);
        }

        [HttpPost]
        public IActionResult ConfirmDelete(int ID , string CourseName)
        {
            repo.Delete(ID);
            repo.Save();
            return RedirectToAction("ShowAll", new { CourseName = CourseName });
        }
    }
}
