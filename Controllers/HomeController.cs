// ============================================================
//  HomeController.cs
//  Handles all guest-facing public pages.
// ============================================================

using GrandLuxeHotel.Data;
using GrandLuxeHotel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrandLuxeHotel.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET /  or  GET /Home/Index
        // Home page — shows up to 4 featured available rooms
        public async Task<IActionResult> Index()
        {
            var featuredRooms = await _db.Rooms
                .Where(r => r.Status == "available")
                .Take(4)
                .ToListAsync();

            return View(featuredRooms);
        }

        // GET /Home/Rooms?type=...&status=...
        // All rooms page with optional filter
        public async Task<IActionResult> Rooms(string? type, string? status)
        {
            var query = _db.Rooms.AsQueryable();

            if (!string.IsNullOrEmpty(type))
                query = query.Where(r => r.RoomType == type);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(r => r.Status == status);

            ViewBag.SelectedType   = type;
            ViewBag.SelectedStatus = status;

            return View(await query.ToListAsync());
        }

        // GET /Home/RoomDetails/5
        public async Task<IActionResult> RoomDetails(int? id)
        {
            if (id == null) return NotFound();
            var room = await _db.Rooms.FindAsync(id);
            if (room == null) return NotFound();
            return View(room);
        }

        // GET /Home/Contact
        public IActionResult Contact()
        {
            return View();
        }

        // POST /Home/Contact
        // Handles the contact form submission — stores message or sends email
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string firstName, string lastName, string email,
                                     string? subject, string message)
        {
            // In production: send email via SMTP or save to DB
            // For demo purposes, we just show a success message
            TempData["ContactSuccess"] =
                $"Thank you, {firstName}! Your message has been received. We will contact you at {email} shortly.";

            return RedirectToAction("Contact");
        }

        // GET /Home/Error
        public IActionResult Error()
        {
            return View();
        }
    }
}
