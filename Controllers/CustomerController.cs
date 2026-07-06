// ============================================================
//  CustomerController.cs
//  Admin management of guest customer records.
// ============================================================

using GrandLuxeHotel.Data;
using GrandLuxeHotel.Filters;
using GrandLuxeHotel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GrandLuxeHotel.Controllers
{
    [AdminAuth]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CustomerController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET /Customer
        // Lists all customers; supports optional search by name or email
        public async Task<IActionResult> Index(string? search)
        {
            var query = _db.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c =>
                    c.FullName.Contains(search) || c.Email.Contains(search));

            ViewBag.Search = search;
            var customers = await query
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(customers);
        }

        // ── Edit ──────────────────────────────────────────

        // GET /Customer/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var customer = await _db.Customers.FindAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST /Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.CustomerId) return BadRequest();

            if (!ModelState.IsValid)
                return View(customer);

            try
            {
                _db.Customers.Update(customer);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Customer {customer.FullName} has been updated.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Customers.AnyAsync(c => c.CustomerId == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction("Index");
        }

        // ── Delete ────────────────────────────────────────

        // GET /Customer/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var customer = await _db.Customers
                .Include(c => c.Bookings)
                .FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST /Customer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _db.Customers
                .Include(c => c.Bookings)
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null) return NotFound();

            // Cascade — EF will delete associated bookings first (configured in DbContext)
            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Customer \"{customer.FullName}\" and all their bookings have been deleted.";
            return RedirectToAction("Index");
        }
    }
}
