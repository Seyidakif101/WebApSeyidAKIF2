using Microsoft.AspNetCore.Mvc;

namespace WebAppSeyidAkif2Business.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
