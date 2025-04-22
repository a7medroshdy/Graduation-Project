using Graduation_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Graduation_Project.Controllers {
    public class DashboardController : Controller {
        public IActionResult Index() {
            DashboardViewModel obj = new DashboardViewModel();
            return View("Index", obj);
        }
    }
}