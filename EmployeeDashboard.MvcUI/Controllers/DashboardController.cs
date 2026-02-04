using Microsoft.AspNetCore.Mvc;

namespace EmployeeDashboard.MvcUI.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
