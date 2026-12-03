using System.Text.RegularExpressions;
using Hobbies_ITFinalProject.Data;
using Hobbies_ITFinalProject.Models;
using Hobbies_ITFinalProject.ViewModels;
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
            await PopulateSuggestionsAsync();
            return View(new ReviewFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewFormViewModel form)
        {
            var review = new Review();

            if (!await TryApplyFormAsync(review, form))
            {
                await PopulateSuggestionsAsync();
                return View(form);
            }

            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            TempData["Message"] = "Review added.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var review = await _db.Reviews
                .Include(r => r.Game)
                .Include(r => r.Member)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review is null) return NotFound();

            var form = new ReviewFormViewModel
            {
                Id = review.Id,
                GameTitle = review.Game?.Title ?? "",
                ReviewerName = review.Member?.Name ?? "",
                Rating = review.Rating,
                HoursPlayed = review.HoursPlayed,
                Comment = review.Comment
            };

            await PopulateSuggestionsAsync();
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ReviewFormViewModel form)
        {
            if (id != form.Id) return BadRequest();

            var review = await _db.Reviews.FindAsync(id);
            if (review is null) return NotFound();

            if (!await TryApplyFormAsync(review, form))
            {
                await PopulateSuggestionsAsync();
                return View(form);
            }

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

        private async Task<bool> TryApplyFormAsync(Review review, ReviewFormViewModel form)
        {
            form.GameTitle = form.GameTitle.Trim();
            form.ReviewerName = form.ReviewerName.Trim();

            if (!ModelState.IsValid) return false;

            var game = await _db.Games.FirstOrDefaultAsync(g => g.Title == form.GameTitle);

            if (game is null)
            {
                if (string.IsNullOrWhiteSpace(form.DeveloperName))
                    ModelState.AddModelError(nameof(form.DeveloperName), "Enter the developer for a new game.");
                if (string.IsNullOrWhiteSpace(form.GenreName))
                    ModelState.AddModelError(nameof(form.GenreName), "Enter the genre for a new game.");
                if (form.ReleaseYear is null)
                    ModelState.AddModelError(nameof(form.ReleaseYear), "Enter the release year for a new game.");

                if (!ModelState.IsValid) return false;

                game = new Game
                {
                    Title = form.GameTitle,
                    Slug = await MakeUniqueSlugAsync(form.GameTitle),
                    ReleaseYear = form.ReleaseYear!.Value,
                    Summary = string.IsNullOrWhiteSpace(form.Summary) ? "No description yet." : form.Summary.Trim(),
                    Developer = await FindOrCreateDeveloperAsync(form.DeveloperName!.Trim()),
                    Genre = await FindOrCreateGenreAsync(form.GenreName!.Trim())
                };
            }

            var member = await _db.Members.FirstOrDefaultAsync(m => m.Name == form.ReviewerName)
                         ?? new Member { Name = form.ReviewerName };

            if (game.Id != 0 && member.Id != 0)
            {
                bool alreadyReviewed = await _db.Reviews.AnyAsync(r =>
                    r.GameId == game.Id && r.MemberId == member.Id && r.Id != review.Id);

                if (alreadyReviewed)
                {
                    ModelState.AddModelError(string.Empty,
                        $"{member.Name} has already reviewed {game.Title}. Edit that review instead.");
                    return false;
                }
            }

            review.Game = game;
            review.Member = member;
            review.Rating = form.Rating;
            review.HoursPlayed = form.HoursPlayed;
            review.Comment = form.Comment?.Trim();
            return true;
        }

        private async Task<Developer> FindOrCreateDeveloperAsync(string name) =>
            await _db.Developers.FirstOrDefaultAsync(d => d.Name == name) ?? new Developer { Name = name };

        private async Task<Genre> FindOrCreateGenreAsync(string name) =>
            await _db.Genres.FirstOrDefaultAsync(g => g.Name == name) ?? new Genre { Name = name };

        private async Task<string> MakeUniqueSlugAsync(string title)
        {
            var baseSlug = Regex.Replace(title.ToLowerInvariant().Replace("'", ""), "[^a-z0-9]+", "-").Trim('-');
            if (baseSlug.Length == 0) baseSlug = "game";
            if (baseSlug.Length > 90) baseSlug = baseSlug[..90];

            var slug = baseSlug;
            var n = 2;
            while (await _db.Games.AnyAsync(g => g.Slug == slug))
                slug = $"{baseSlug}-{n++}";

            return slug;
        }

        private async Task PopulateSuggestionsAsync()
        {
            ViewBag.GameTitles = await _db.Games.OrderBy(g => g.Title).Select(g => g.Title).ToListAsync();
            ViewBag.ReviewerNames = await _db.Members.OrderBy(m => m.Name).Select(m => m.Name).ToListAsync();
            ViewBag.DeveloperNames = await _db.Developers.OrderBy(d => d.Name).Select(d => d.Name).ToListAsync();
            ViewBag.GenreNames = await _db.Genres.OrderBy(g => g.Name).Select(g => g.Name).ToListAsync();
        }
    }
}