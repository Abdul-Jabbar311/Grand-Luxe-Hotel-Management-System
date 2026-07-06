// ============================================================
//  Model: Customer
//  Represents a guest who has made at least one booking.
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace GrandLuxeHotel.Models
{
    public class Customer
    {
        // Primary key
        public int CustomerId { get; set; }

        // Guest's full name
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        // Contact email
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        public string Email { get; set; } = string.Empty;

        // Contact phone number
        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(20, ErrorMessage = "Phone cannot exceed 20 characters.")]
        public string Phone { get; set; } = string.Empty;

        // Timestamp of first record creation
        [Display(Name = "Registered")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property — one customer can have many bookings
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
