// ============================================================
//  DbSeeder.cs
//  Seeds default admin account and sample rooms on first run.
// ============================================================

using GrandLuxeHotel.Models;

namespace GrandLuxeHotel.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // ── Seed admin account ────────────────────────
            if (!context.Admins.Any())
            {
                context.Admins.Add(new Admin
                {
                    Username = "admin",
                    // BCrypt hash of "admin123" (cost factor 11)
                    Password = BCrypt.Net.BCrypt.HashPassword("admin123")
                });
                context.SaveChanges();
            }

            // ── Seed sample rooms ─────────────────────────
            if (!context.Rooms.Any())
            {
                context.Rooms.AddRange(
                    new Room
                    {
                        RoomNumber  = "101",
                        RoomType    = "Standard Room",
                        Price       = 120.00m,
                        Status      = "available",
                        Description = "Comfortable standard room featuring a queen-sized bed, en-suite bathroom, flat-screen TV, and complimentary Wi-Fi."
                    },
                    new Room
                    {
                        RoomNumber  = "201",
                        RoomType    = "Deluxe Room",
                        Price       = 220.00m,
                        Status      = "available",
                        Description = "Spacious deluxe room with a king-sized bed, premium furnishings, city views, and a luxurious marble bathroom."
                    },
                    new Room
                    {
                        RoomNumber  = "301",
                        RoomType    = "Family Room",
                        Price       = 280.00m,
                        Status      = "available",
                        Description = "Ideal for families — features two bedrooms, a living area, bunk beds for children, and a well-equipped kitchenette."
                    },
                    new Room
                    {
                        RoomNumber  = "401",
                        RoomType    = "Executive Suite",
                        Price       = 450.00m,
                        Status      = "available",
                        Description = "Our signature Executive Suite offers a panoramic city view, separate living room, butler service, and a private jacuzzi."
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
