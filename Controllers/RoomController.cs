// ============================================================
//  RoomController.cs
//  Admin CRUD operations for Hotel Rooms.
// ============================================================

using GrandLuxeHotel.Data;
using GrandLuxeHotel.Filters;
using GrandLuxeHotel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrandLuxeHotel.Controllers
{
    [AdminAuth]   // all actions in this controller require admin login
    public class RoomController : Controller
    {
        private readonly ApplicationDbContext _db;

        public RoomController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET /Room
        // Lists all rooms in the admin panel
        public async Task<IActionResult> Index()
        {
            var rooms = await _db.Rooms
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();
            return View(rooms);
        }

        // ── Create ────────────────────────────────────────

        // GET /Room/Create
        public IActionResult Create()
        {
            return View(new Room());
        }

        // POST /Room/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room room)
        {
            if (!ModelState.IsValid)
                return View(room);

            // Check for duplicate room number
            bool exists = await _db.Rooms.AnyAsync(r => r.RoomNumber == room.RoomNumber);
            if (exists)
            {
                ModelState.AddModelError("RoomNumber", "A room with this number already exists.");
                return View(room);
            }

            _db.Rooms.Add(room);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Room {room.RoomNumber} has been added successfully.";
            return RedirectToAction("Index");
        }

        // ── Edit ──────────────────────────────────────────

        // GET /Room/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var room = await _db.Rooms.FindAsync(id);
            if (room == null) return NotFound();
            return View(room);
        }

        // POST /Room/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (id != room.RoomId) return BadRequest();

            if (!ModelState.IsValid)
                return View(room);

            // Ensure room number uniqueness (excluding current room)
            bool duplicate = await _db.Rooms.AnyAsync(
                r => r.RoomNumber == room.RoomNumber && r.RoomId != id);
            if (duplicate)
            {
                ModelState.AddModelError("RoomNumber", "Another room already uses this number.");
                return View(room);
            }

            try
            {
                _db.Rooms.Update(room);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Room {room.RoomNumber} has been updated.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Rooms.AnyAsync(r => r.RoomId == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction("Index");
        }

        // ── Delete ────────────────────────────────────────

        // GET /Room/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var room = await _db.Rooms
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.RoomId == id);
            if (room == null) return NotFound();
            return View(room);
        }

        // POST /Room/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _db.Rooms.FindAsync(id);
            if (room == null) return NotFound();

            // Prevent deletion if room has active bookings
            bool hasBookings = await _db.Bookings.AnyAsync(b => b.RoomId == id);
            if (hasBookings)
            {
                TempData["Error"] = "Cannot delete room — it has existing bookings.";
                return RedirectToAction("Index");
            }

            _db.Rooms.Remove(room);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Room {room.RoomNumber} has been deleted.";
            return RedirectToAction("Index");
        }
    }
}
