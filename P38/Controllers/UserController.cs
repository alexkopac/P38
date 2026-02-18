using Microsoft.AspNetCore.Mvc;

namespace P38.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
