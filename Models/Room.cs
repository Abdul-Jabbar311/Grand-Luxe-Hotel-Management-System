// ============================================================
//  Model: Room
//  Represents a hotel room stored in the database.
// ============================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GrandLuxeHotel.Models
{
    public class Room
    {
        // Primary key
        public int RoomId { get; set; }

        // Unique room identifier (e.g. "101")
        [Required(ErrorMessage = "Room number is required.")]
        [StringLength(50, ErrorMessage = "Room number cannot exceed 50 characters.")]
        [Display(Name = "Room Number")]
        public string RoomNumber { get; set; } = string.Empty;

        // Category of the room
        [Required(ErrorMessage = "Room type is required.")]
        [StringLength(50, ErrorMessage = "Room type cannot exceed 50 characters.")]
        [Display(Name = "Room Type")]
        public string RoomType { get; set; } = string.Empty;

        // Nightly rate — stored as decimal(18,2) in SQL Server
        [Required(ErrorMessage = "Price is required.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0.")]
        [Display(Name = "Price per Night ($)")]
        public decimal Price { get; set; }

        // Room availability — "available", "occupied", "maintenance"
        [Required(ErrorMessage = "Status is required.")]
        [StringLength(20)]
        public string Status { get; set; } = "available";

        // Optional long description
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        // Optional image URL; falls back to a default per type if empty
        [StringLength(500)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        // Navigation property — one room can have many bookings
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
