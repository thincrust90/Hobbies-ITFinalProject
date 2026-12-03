using Hobbies_ITFinalProject.Data;
using Hobbies_ITFinalProject.Models;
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

        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new Review { Rating = 5 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GameId,MemberId,Rating,HoursPlayed,Comment")] Review review)
        {
            await CheckForDuplicateAsync(review);

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(review);
                return View(review);
            }

            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            TempData["Message"] = "Review added.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var review = await _db.Reviews.FindAsync(id);
            if (review is null) return NotFound();

            await PopulateDropdownsAsync(review);
            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,GameId,MemberId,Rating,HoursPlayed,Comment")] Review review)
        {
            if (id != review.Id) return BadRequest();
            if (!await _db.Reviews.AnyAsync(r => r.Id == id)) return NotFound();

            await CheckForDuplicateAsync(review);

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(review);
                return View(review);
            }

            _db.Reviews.Update(review);
            await _db.SaveChangesAsync();

            TempData["Message"] = "Review updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var review = await _db.Reviews
                .Include(r => r.Game)
                .Include(r => r.Member)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review is null) return NotFound();
            return View(review);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _db.Reviews.FindAsync(id);
            if (review is not null)
            {
                _db.Reviews.Remove(review);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Review deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(Review? review = null)
        {
            var games = await _db.Games.OrderBy(g => g.Title).ToListAsync();
            var members = await _db.Members.OrderBy(m => m.Name).ToListAsync();

            ViewBag.Games = new SelectList(games, "Id", "Title", review?.GameId);
            ViewBag.Reviewers = new SelectList(members, "Id", "Name", review?.MemberId);
        }

        private async Task CheckForDuplicateAsync(Review review)
        {
            bool alreadyReviewed = await _db.Reviews.AnyAsync(r =>
                r.GameId == review.GameId &&
                r.MemberId == review.MemberId &&
                r.Id != review.Id);

            if (alreadyReviewed)
            {
                ModelState.AddModelError(string.Empty,
                    "That person has already reviewed this game. Edit their existing review instead.");
            }
        }
    }
}