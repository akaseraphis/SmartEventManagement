using Microsoft.AspNetCore.Mvc;
using SmartEventSystem.Data;
using SmartEventSystem.Models;

namespace SmartEventSystem.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: Bookings/Create
        public IActionResult Create(int eventId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");

            // 🔒 Only logged-in members can access booking page
            if (userId == null || role != "Member")
            {
                return RedirectToAction("Login", "Account");
            }

            var booking = new Booking
            {
                EventId = eventId
            };

            return View(booking);
        }

        // ✅ POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");

            // 🔒 Restrict booking to Members only
            if (userId == null || role != "Member")
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(booking);
            }

            var ev = await _context.Events.FindAsync(booking.EventId);

            // ❌ Check event exists and enough seats available
            if (ev == null || ev.AvailableSeats < booking.Quantity)
            {
                ModelState.AddModelError("", "Not enough seats available.");
                return View(booking);
            }

            // ✅ Reduce available seats
            ev.AvailableSeats -= booking.Quantity;

            booking.UserId = userId.Value;
            booking.BookingDate = DateTime.Now;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Events");
        }
    }
}