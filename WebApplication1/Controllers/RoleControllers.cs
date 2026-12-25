using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class RoleControllers : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
