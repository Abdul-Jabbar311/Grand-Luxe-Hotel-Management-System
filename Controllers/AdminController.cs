// ============================================================
//  AdminController.cs
//  Handles admin authentication and the dashboard.
// ============================================================

using GrandLuxeHotel.Data;
using GrandLuxeHotel.Filters;
using GrandLuxeHotel.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrandLuxeHotel.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ── Login ─────────────────────────────────────────

        // GET /Admin/Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("AdminId") != null)
                return RedirectToAction("Dashboard");

            return View();
        }

        // POST /Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var admin = await _db.Admins
                .FirstOrDefaultAsync(a =>
                    a.Username.ToLower() == model.Username.ToLower());

            if (admin == null ||
                !BCrypt.Net.BCrypt.Verify(model.Password, admin.Password))
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            HttpContext.Session.SetInt32("AdminId", admin.AdminId);
            HttpContext.Session.SetString("AdminUsername", admin.Username);

            return RedirectToAction("Dashboard");
        }

        // ── Logout ────────────────────────────────────────

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ── Dashboard ─────────────────────────────────────

        [AdminAuth]   
        public async Task<IActionResult> Dashboard()
        {
            var model = new DashboardViewModel
            {
                TotalRooms = await _db.Rooms.CountAsync(),
                TotalCustomers = await _db.Customers.CountAsync(),
                TotalBookings = await _db.Bookings.CountAsync(),
                TotalRevenue = await _db.Bookings.SumAsync(b => (decimal?)b.TotalAmount) ?? 0,
                AvailableRooms = await _db.Rooms.CountAsync(r => r.Status == "available"),
                OccupiedRooms = await _db.Rooms.CountAsync(r => r.Status == "occupied"),
                MaintenanceRooms = await _db.Rooms.CountAsync(r => r.Status == "maintenance"),

                RecentBookings = await _db.Bookings
                    .Include(b => b.Customer)
                    .Include(b => b.Room)
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(6)
                    .ToListAsync()
            };

            ViewBag.AdminUsername = HttpContext.Session.GetString("AdminUsername");

            return View(model);
        }
    }
}