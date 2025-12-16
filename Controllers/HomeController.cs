using Microsoft.AspNetCore.Mvc;

namespace MVCintro.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<string> names = new List<string>()
            {
                "Ehber",
                "Ruslan",
                "Mayis",
                "Elnur"
            };


            return View(names);
        }
    }
}
