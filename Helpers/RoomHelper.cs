// ============================================================
//  RoomHelper.cs
//  Static helpers for Razor Views — badge HTML and default images.
// ============================================================

namespace GrandLuxeHotel
{
    public static class RoomHelper
    {
        // Returns an HTML badge string for a room's status
        public static string StatusBadge(string status) => status switch
        {
            "available"   => "<span class=\"badge badge-available\">Available</span>",
            "occupied"    => "<span class=\"badge badge-occupied\">Occupied</span>",
            "maintenance" => "<span class=\"badge badge-maintenance\">Maintenance</span>",
            _             => $"<span class=\"badge bg-secondary\">{status}</span>"
        };

        // Returns a default Unsplash image URL based on room type
        public static string GetImage(string roomType) => roomType switch
        {
            "Standard Room"   => "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=600",
            "Deluxe Room"     => "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=600",
            "Family Room"     => "https://images.unsplash.com/photo-1591088398332-8a7791972843?w=600",
            "Executive Suite" => "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?w=600",
            _                 => "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=600"
        };
    }
}
