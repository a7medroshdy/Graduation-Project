using System.Text.Json;
using Graduation_Project.Models;
using Graduation_Project.Repositories;
using Graduation_Project.Repositories.Interfaces;
using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Graduation_Project.Controllers
{
    public class RecommendationController : Controller
    {
        public RecommendationController() {}

        public IActionResult Recommend(RecommendationViewModel obj)
        {
            return View("recommendation", obj);
        }
    }
}
