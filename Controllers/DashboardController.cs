using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyAuthApp.Controllers
{
    [Authorize]  // ← Add this line!
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}