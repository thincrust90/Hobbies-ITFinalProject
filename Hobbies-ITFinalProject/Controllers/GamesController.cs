using Microsoft.AspNetCore.Mvc;

namespace Hobbies_ITFinalProject.Controllers
{
    public class GamesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
