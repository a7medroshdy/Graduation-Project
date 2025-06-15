using Graduation_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Graduation_Project.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Graduation_Project.ViewModels.Quiz;

namespace Graduation_Project.Controllers
{
    public class QuizController : Controller
    {
        IQuizRepo repo;
        ICourseRepo courseRepo;
        IEnrollmentRepo _enrollmentRepo;
        UserManager<ApplicationUser> _userManager;

        public QuizController(IQuizRepo repo, ICourseRepo courseRepo, UserManager<ApplicationUser> userManager
            , IEnrollmentRepo enrollmentRepo)
        {
            this.repo = repo;
            this.courseRepo = courseRepo;
            _userManager = userManager;
            _enrollmentRepo = enrollmentRepo;
        }

        // [Authorize]
        // public async Task<IActionResult> ShowAll(int CourseID)
        // {
        //     var user = await _userManager.GetUserAsync(User);
        //     Course course = await _courseRepo.GetByIDWithQuizzesAsync(CourseID);

        //     if (await _userManager.IsInRoleAsync(user, "Student"))
        //     {
        //         bool flag = await _enrollmentRepo.IsStudentEnrolledAsync(user.Id, CourseID);

        //         if (!flag)
        //         {
        //             return Forbid();
        //         }
        //     }

        //     ViewBag.CourseName = course.Title;
        //     ICollection<Quiz>? quizzes = course.Quizzes;
        //     return View("ShowAll", quizzes);
        // }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Add(int CourseID)
        {
            AddQuizViewModel model = new AddQuizViewModel();
            model.CourseID = CourseID;
            model.course = await courseRepo.GetByIdAsync(CourseID);

            return View("Add", model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveAdd(AddQuizViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.course = await courseRepo.GetByIdAsync(model.CourseID);
                Quiz newQuiz = new Quiz()
                {
                    CourseID = model.CourseID,
                    Title = model.Title,
                    DifficultyLevel = model.DifficultyLevel
                };

                await repo.CreateAsync(newQuiz);
                return RedirectToAction("Details", "Course", new { CourseID = model.CourseID });
            }
            return View("Add",model);
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Edit(int ID)
        {
            Quiz quiz = await repo.GetByIDWithCourse(ID);
            if (quiz == null)
            {
                return NotFound();
            }

            AddQuizViewModel model = new AddQuizViewModel()
            {
                ID = ID,
                CourseID = quiz.CourseID,
                Title = quiz.Title,
                DifficultyLevel = quiz.DifficultyLevel,
                course = quiz.Course
            };

            return View("Edit", model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveEdit(AddQuizViewModel model)
        {
            model.course = await courseRepo.GetByIdAsync(model.CourseID);

            Quiz quiz = await repo.GetByIDWithCourse(model.ID);
            quiz.Title = model.Title;
            quiz.DifficultyLevel = model.DifficultyLevel;

            await repo.UpdateAsync(quiz);
            return RedirectToAction("Details", "Course", new { CourseID = model.CourseID });
        }

        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> Delete(int ID)
        {
            Quiz quiz = await repo.GetByIDWithCourse(ID);
            if (quiz == null)
            {
                return NotFound();
            }

            return View("Delete", quiz);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Instructor")]
        public async Task<IActionResult> SaveDelete(int ID)
        {
            Quiz quiz = await repo.GetByIDWithCourse(ID);
            await repo.DeleteAsync(quiz);
            return RedirectToAction("Details", "Course", new { CourseID = quiz.CourseID });
        }
    }
}