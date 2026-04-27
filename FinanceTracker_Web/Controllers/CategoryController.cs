using Microsoft.AspNetCore.Mvc;

namespace FinanceTracker_Web.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
