using Microsoft.AspNetCore.Mvc;

namespace Hobbies_ITFinalProject.Controllers
{
    public class ReviewsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
