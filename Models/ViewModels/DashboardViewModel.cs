// ViewModel for the Admin Dashboard statistics page
using GrandLuxeHotel.Models;

namespace GrandLuxeHotel.Models.ViewModels
{
    public class DashboardViewModel
    {
        // ── Stat cards ────────────────────────────────
        public int TotalRooms      { get; set; }
        public int TotalCustomers  { get; set; }
        public int TotalBookings   { get; set; }
        public decimal TotalRevenue { get; set; }

        // ── Availability ──────────────────────────────
        public int AvailableRooms  { get; set; }
        public int OccupiedRooms   { get; set; }
        public int MaintenanceRooms { get; set; }

        // ── Recent bookings table (last 6) ────────────
        public List<Booking> RecentBookings { get; set; } = new();
    }
}
