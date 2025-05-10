using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Graduation_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Graduation_Project.Repositories;

namespace Graduation_Project.Controllers
{
    public class QuestionController : Controller
    {
        IQuestionRepo repo;
        IQuizRepo quizRepo;
        ICourseRepo courseRepo;
        IEnrollmentRepo enrollmentRepo;
        UserManager<ApplicationUser> userManager;

        public QuestionController(IQuestionRepo repo, IQuizRepo quizRepo, IEnrollmentRepo enrollmentRepo
            , UserManager<ApplicationUser> userManager, ICourseRepo courseRepo)
        {
            this.repo = repo;
            this.quizRepo = quizRepo;
            this.courseRepo = courseRepo;
            this.userManager = userManager;
            this.enrollmentRepo = enrollmentRepo;
        }

        [Authorize]
        public async Task<IActionResult> ShowAll(int QuizID)
        {
            var user = await userManager.GetUserAsync(User);
            Quiz quiz = await quizRepo.GetByIdAsync(QuizID);
            Course course = await courseRepo.GetByIdAsync(quiz.CourseID);

            if (await userManager.IsInRoleAsync(user, "Student"))
            {
                //Course course = await courseRepo.GetByNameAsync(CourseName);
                bool isEnrolled = await enrollmentRepo.IsStudentEnrolledAsync(user.Id,course.ID);

                if (!isEnrolled)
                {
                    return Forbid();
                }
            }

            var questions = await repo.GetByQuizName(quiz.Title);
            ViewBag.QuizName = quiz.Title;
            ViewBag.CourseName = course.Title;
            ViewBag.CourseID = course.ID;
            return View("ShowAll", questions);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Add(string QuizName, string CourseName)
        {
            AddQuestionViewModel model = new AddQuestionViewModel()
            {
                //QuizName = QuizName
            };
            ViewBag.CourseName = CourseName;

            Quiz quiz = await quizRepo.GetByNameAsync(QuizName);
            ViewBag.QuizID = quiz.ID;
            return View("Add", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAdd(AddQuestionViewModel model, int QuizID)
        {
            if (ModelState.IsValid)
            {
                //Quiz quiz = await quizRepo.GetByNameAsync(model.QuizName, CourseName);

                //if (quiz == null)
                //{
                //    ModelState.AddModelError("QuizName", $"There is no quiz with this name for {CourseName} course.");
                //    return View("Add", model);
                //}

                Question question = new Question()
                {
                    Text = model.Text,
                    AnswerOptions = model.AnswerOptions,
                    CorrectAnswer = model.CorrectAnswer,
                    QuizID = QuizID
                };

                Quiz quiz = await quizRepo.GetByIdAsync(QuizID);

                await repo.CreateAsync(question);
                //return RedirectToAction("ShowAll", new { QuizName = quiz.Title, CourseName = CourseName });
            }
            return View("Add", model);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int QuestionId, string QuizName, string CourseName)
        {
            Question question = await repo.GetByIdAsync(QuestionId);

            AddQuestionViewModel model = new AddQuestionViewModel()
            {
                Text = question.Text,
                AnswerOptions = question.AnswerOptions,
                CorrectAnswer = question.CorrectAnswer,
            };
            ViewBag.QuestionId = QuestionId;
            ViewBag.CourseName = CourseName;

            Quiz quiz = await quizRepo.GetByNameAsync(QuizName);
            ViewBag.QuizID = quiz.ID;
            return View("Edit", model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveEdit(AddQuestionViewModel model, string CourseName, int QuestionId, int QuizID)
        {
            if (ModelState.IsValid)
            {
                //Quiz quiz = await quizRepo.GetByNameAsync(model.QuizName, CourseName);

                //if (quiz == null)
                //{
                //    ModelState.AddModelError("QuizName", $"There is no quiz with this name for {CourseName} course.");
                //    return View("Edit", model);
                //}

                Question question = await repo.GetByIdAsync(QuestionId);
                Quiz quiz = await quizRepo.GetByIdAsync(QuizID);


                question.Text = model.Text;
                question.QuizID = quiz.ID;
                question.AnswerOptions = model.AnswerOptions;
                question.CorrectAnswer = model.CorrectAnswer;
                return RedirectToAction("ShowAll", new { QuizName = quiz.Title, CourseName = CourseName });
            }
            return View("Edit", model);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Delete(int QuestionId, string CourseName, string QuizName)
        {
            Question question = await repo.GetByIdAsync(QuestionId);
            ViewBag.CourseName = CourseName;
            ViewBag.QuizName = QuizName;
            return View("Delete", question);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmDelete(int QuestionId, string QuizName, string CourseName)
        {
            Question Question = await repo.GetByIdAsync(QuestionId);
            await repo.DeleteAsync(Question);
            return RedirectToAction("ShowAll", new { QuizName = QuizName, CourseName = CourseName });
        }
    }
}
