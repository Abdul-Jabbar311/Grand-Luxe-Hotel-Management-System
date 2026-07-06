// ============================================================
//  BookingManagementController.cs
//  Admin view and management of all hotel bookings.
// ============================================================

using GrandLuxeHotel.Data;
using GrandLuxeHotel.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrandLuxeHotel.Controllers
{
    [AdminAuth]
    public class BookingManagementController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BookingManagementController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET /BookingManagement
        // Lists all bookings; supports optional search by guest name or room number
        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                // Search by booking ID, guest name, or room number
                query = query.Where(b =>
                    b.Customer!.FullName.Contains(search) ||
                    b.Room!.RoomNumber.Contains(search)   ||
                    b.BookingId.ToString().Contains(search));
            }

            var bookings = await query
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            ViewBag.Search = search;
            return View(bookings);
        }

        // GET /BookingManagement/Delete/5
        // Shows a confirmation page before deleting
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _db.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null) return NotFound();
            return View(booking);
        }

        // POST /BookingManagement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _db.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null) return NotFound();

            // Restore room to available when booking is cancelled
            if (booking.Room != null)
                booking.Room.Status = "available";

            _db.Bookings.Remove(booking);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Booking #{id} has been deleted and the room has been restored to available.";
            return RedirectToAction("Index");
        }
    }
}
