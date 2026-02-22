using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartEventSystem.Data;
using SmartEventSystem.Models;

namespace SmartEventSystem.Controllers
{
    public class InquiriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InquiriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET: Inquiries
        public async Task<IActionResult> Index()
        {
            return View(await _context.Inquiries.ToListAsync());
        }

        // ✅ GET: Inquiries/Create
        // 🔓 Accessible to both Guests and Members
        public IActionResult Create()
        {
            return View();
        }

        // ✅ POST: Inquiries/Create
        // 🔓 No login restriction (Guests + Members allowed)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inquiry inquiry)
        {
            if (ModelState.IsValid)
            {
                inquiry.DateSubmitted = DateTime.Now;

                _context.Inquiries.Add(inquiry);
                await _context.SaveChangesAsync();

                // Redirect back to Home after successful submission
                return RedirectToAction("Index", "Home");
            }

            return View(inquiry);
        }
    }
}