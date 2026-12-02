using Hobbies_ITFinalProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hobbies_ITFinalProject.Controllers
{
    public class GamesController : Controller
    {
        private readonly GameReviewContext _db;

        public GamesController(GameReviewContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var featured = await _db.Games
                .Include(g => g.Genre)
                .Include(g => g.FeaturedBy)
                .Where(g => g.FeaturedByMemberId != null)
                .OrderBy(g => g.FeaturedByMemberId).ThenBy(g => g.Title)
                .AsNoTracking()
                .ToListAsync();

            return View(featured);
        }

        public async Task<IActionResult> Details(string id)
        {
            var game = await _db.Games
                .Include(g => g.Developer)
                .Include(g => g.Genre)
                .Include(g => g.FeaturedBy)
                .Include(g => g.Reviews).ThenInclude(r => r.Member)
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Slug == id);

            if (game is null) return NotFound();
            return View(game);
        }
    }
}