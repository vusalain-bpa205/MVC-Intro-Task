
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class HomeControllers : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
