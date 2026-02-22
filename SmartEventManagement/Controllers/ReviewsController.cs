using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartEventSystem.Data;
using SmartEventSystem.Models;

namespace SmartEventSystem.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: Reviews/Create
        public async Task<IActionResult> Create(int eventId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");

            // 🔒 Only Members can access review page
            if (userId == null || role != "Member")
            {
                return RedirectToAction("Login", "Account");
            }

            // ✅ Check if user has booked this event
            var hasBooking = await _context.Bookings
                .AnyAsync(b => b.UserId == userId && b.EventId == eventId);

            if (!hasBooking)
            {
                return RedirectToAction("Details", "Events", new { id = eventId });
            }

            Review review = new Review
            {
                EventId = eventId
            };

            return View(review);
        }

        // ✅ POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? role = HttpContext.Session.GetString("UserRole");

            // 🔒 Only Members allowed
            if (userId == null || role != "Member")
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(review);
            }

            // ✅ PART 2 — Check if user has booked this event
            var hasBooking = await _context.Bookings
                .AnyAsync(b => b.UserId == userId && b.EventId == review.EventId);

            if (!hasBooking)
            {
                ModelState.AddModelError("", "You must book this event before reviewing.");
                return View(review);
            }

            // ✅ PART 3 — Prevent duplicate reviews
            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.UserId == userId && r.EventId == review.EventId);

            if (existingReview != null)
            {
                ModelState.AddModelError("", "You have already reviewed this event.");
                return View(review);
            }

            review.UserId = userId.Value;
            review.ReviewDate = DateTime.Now;

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Events", new { id = review.EventId });
        }
    }
}