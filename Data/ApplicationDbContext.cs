// ============================================================
//  ApplicationDbContext.cs
//  Entity Framework Core DbContext for Grand Luxe Hotel
// ============================================================

using GrandLuxeHotel.Models;
using Microsoft.EntityFrameworkCore;

namespace GrandLuxeHotel.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor — receives options (connection string) injected by DI
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // ── DbSets — one per database table ──────────────
        public DbSet<Admin>    Admins    { get; set; }
        public DbSet<Room>     Rooms     { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking>  Bookings  { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Table names ───────────────────────────────
            modelBuilder.Entity<Admin>().ToTable("Admins");
            modelBuilder.Entity<Room>().ToTable("Rooms");
            modelBuilder.Entity<Customer>().ToTable("Customers");
            modelBuilder.Entity<Booking>().ToTable("Bookings");

            // ── Unique constraints ────────────────────────
            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.Username)
                .IsUnique();

            // ── Booking → Customer (restrict delete) ─────
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Booking → Room (restrict delete) ─────────
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
