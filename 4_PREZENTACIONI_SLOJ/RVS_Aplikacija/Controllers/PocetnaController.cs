using Microsoft.AspNetCore.Mvc;

namespace RVS_Aplikacija.Controllers
{
    public class PocetnaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Greska()
        {
            return View();
        }
    }
}