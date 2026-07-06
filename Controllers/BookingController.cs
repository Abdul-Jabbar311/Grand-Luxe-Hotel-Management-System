using GrandLuxeHotel.Data;
using GrandLuxeHotel.Models;
using GrandLuxeHotel.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GrandLuxeHotel.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BookingController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Booking/Create
        public async Task<IActionResult> Create(int? roomId)
        {
            var availableRooms = await _db.Rooms
                .Where(r => r.Status == "available")
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();

            ViewBag.RoomList = new SelectList(
                availableRooms.Select(r => new
                {
                    r.RoomId,
                    Display = $"Room {r.RoomNumber} — {r.RoomType} ({r.Price:F2}/night)"
                }),
                "RoomId",
                "Display",
                roomId
            );

            ViewBag.RoomPrices = System.Text.Json.JsonSerializer.Serialize(
                availableRooms.ToDictionary(r => r.RoomId, r => r.Price)
            );

            return View(new BookingViewModel
            {
                RoomId = roomId ?? 0,
                CheckInDate = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(1)
            });
        }

        // POST: Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel model)
        {
            if (model.CheckOutDate <= model.CheckInDate)
            {
                ModelState.AddModelError("CheckOutDate",
                    "Check-out must be after check-in.");
            }

            if (!ModelState.IsValid)
            {
                await RepopulateRoomList(model.RoomId);
                return View(model);
            }

            var room = await _db.Rooms.FindAsync(model.RoomId);

            if (room == null || room.Status != "available")
            {
                ModelState.AddModelError("RoomId",
                    "Room is no longer available.");

                await RepopulateRoomList(model.RoomId);
                return View(model);
            }

            var customer = await _db.Customers
                .FirstOrDefaultAsync(c => c.Email == model.Email);

            if (customer == null)
            {
                customer = new Customer
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    CreatedAt = DateTime.Now
                };

                _db.Customers.Add(customer);
                await _db.SaveChangesAsync();
            }

            int nights = (model.CheckOutDate - model.CheckInDate).Days;
            decimal total = nights * room.Price;

            var booking = new Booking
            {
                CustomerId = customer.CustomerId,
                RoomId = room.RoomId,
                CheckInDate = model.CheckInDate,
                CheckOutDate = model.CheckOutDate,
                TotalAmount = total,
                CreatedAt = DateTime.Now
            };

            _db.Bookings.Add(booking);

            room.Status = "occupied";

            await _db.SaveChangesAsync();

            return RedirectToAction("Success", new { id = booking.BookingId });
        }

        // GET: Booking/Success
        public async Task<IActionResult> Success(int id)
        {
            var booking = await _db.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
                return NotFound();

            return View(booking);
        }

        // Helper
        private async Task RepopulateRoomList(int selectedId)
        {
            var availableRooms = await _db.Rooms
                .Where(r => r.Status == "available")
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();

            ViewBag.RoomList = new SelectList(
                availableRooms.Select(r => new
                {
                    r.RoomId,
                    Display = $"Room {r.RoomNumber} — {r.RoomType} ({r.Price:F2}/night)"
                }),
                "RoomId",
                "Display",
                selectedId
            );

            ViewBag.RoomPrices = System.Text.Json.JsonSerializer.Serialize(
                availableRooms.ToDictionary(r => r.RoomId, r => r.Price)
            );
        }
    }
}