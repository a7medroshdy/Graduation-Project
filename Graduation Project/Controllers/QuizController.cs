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

        public QuizController(IQuizRepo repo, ICourseRepo courseRepo, UserManager<ApplicationUser> userManager
            , IEnrollmentRepo enrollmentRepo)
        {
            this.repo = repo;
            this.courseRepo = courseRepo;
            this.userManager = userManager;
            this.enrollmentRepo = enrollmentRepo;
        }

        [Authorize]
        //public async Task<IActionResult> ShowAll(int CourseID)
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    //Course course = await courseRepo.GetByNameAsync(CourseName);

        //    if (await _userManager.IsInRoleAsync(user, "Student"))
        //    {
        //        var enrollment = _enrollmentRepo.GetByIDAndStudentID(course.ID, user.Id);

        //        if (enrollment == null)
        //        {
        //            return Forbid();
        //        }
        //    }

        //    //ViewBag.CourseName = course.Title;
        //    //List<Quiz>? quizzes = await courseRepo.GetAllQuizzesAsync(course);
        //    //return View("ShowAll", quizzes);
        //}

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Add(string CourseName)
        {
            AddQuizViewModel model = new AddQuizViewModel();
            //model.CourseName = CourseName;
            Course course = await courseRepo.GetByNameAsync(CourseName);
            ViewBag.CourseID = course.ID;
            return View("Add", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAdd(AddQuizViewModel model, int CourseID)
        {
            if (ModelState.IsValid)
            {
                //Course course = await _courseRepo.GetByNameAsync(model.CourseName);

                //if (quiz != null)
                //{
                //    ModelState.AddModelError("Title", $"There is already a quiz with this title for this course.");
                //    return View("Add", model);
                //}

                Quiz newQuiz = new Quiz()
                {
                    Title = model.Title,
                    DifficultyLevel = model.DifficultyLevel,
                    CourseID = CourseID
                };

                await repo.CreateAsync(newQuiz);

                Course course = await courseRepo.GetByIdAsync(CourseID);
                return RedirectToAction("ShowAll", new { CourseName = course.Title });
            }

            return View("Add", model);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int ID, string CourseName)
        {
            Quiz quiz = await repo.GetByIdAsync(ID);

            AddQuizViewModel model = new AddQuizViewModel()
            {
                Title = quiz.Title,
                DifficultyLevel = quiz.DifficultyLevel,
            };
            ViewBag.ID = ID;

            Course course = await courseRepo.GetByNameAsync(CourseName);
            ViewBag.CourseID = course.ID;
            return View("Edit", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEdit(AddQuizViewModel model, int ID, int CourseID)
        {
            if (ModelState.IsValid)
            {
                Course course = await courseRepo.GetByIdAsync(CourseID);

                if (course == null)
                {
                    ModelState.AddModelError("CourseName", "There is no course with this name");
                    return View("Edit", model);
                }

                Quiz quizExist = await repo.GetByNameAsync(model.Title);

                if (quizExist != null && quizExist.ID != ID)
                {
                    ModelState.AddModelError("Title", $"There is a quiz with this title for this course.");
                    return View("Add", model);
                }

                Quiz quiz = await repo.GetByIdAsync(ID);

                quiz.Title = model.Title;
                quiz.ID = course.ID;
                return RedirectToAction("ShowAll",new {CourseName = course.Title});
            }
            return View("Edit", model);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Delete(int ID, string CourseName)
        {
            ViewBag.CourseName = CourseName;
            Quiz quiz = await repo.GetByIdAsync(ID);
            return View("Delete", quiz);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmDelete(int ID, string CourseName)
        {
            Quiz Quiz = await repo.GetByIdAsync(ID);
            await repo.DeleteAsync(Quiz);
            return RedirectToAction("ShowAll", new { CourseName = CourseName });
        }
    }
}
