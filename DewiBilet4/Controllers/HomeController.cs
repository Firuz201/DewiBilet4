using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DewiBilet4.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
