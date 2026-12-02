using Hobbies_ITFinalProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Hobbies_ITFinalProject.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly GameReviewContext _db;
        public ReviewsController(GameReviewContext db) => _db = db;

        public async Task<IActionResult> Index(int? memberId)
        {
            var reviews = _db.Reviews
                .Include(r => r.Game!).ThenInclude(g => g.Genre)
                .Include(r => r.Member)
                .AsNoTracking();

            if (memberId is not null)
                reviews = reviews.Where(r => r.MemberId == memberId);

            var members = await _db.Members.OrderBy(m => m.Name).ToListAsync();
            ViewBag.Members = new SelectList(members, "Id", "Name", memberId);

            return View(await reviews.OrderBy(r => r.Game!.Title).ToListAsync());
        }
    }
}
