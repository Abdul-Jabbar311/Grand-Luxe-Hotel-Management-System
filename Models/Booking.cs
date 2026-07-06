// ============================================================
//  Model: Booking
//  Represents a room reservation made by a customer.
// ============================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GrandLuxeHotel.Models
{
    public class Booking
    {
        // Primary key
        public int BookingId { get; set; }

        // Foreign key → Customer
        [Required]
        public int CustomerId { get; set; }

        // Foreign key → Room
        [Required]
        public int RoomId { get; set; }

        // Check-in date (date only, no time component)
        [Required(ErrorMessage = "Check-in date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-In Date")]
        public DateTime CheckInDate { get; set; }

        // Check-out date — must be after check-in (validated in controller)
        [Required(ErrorMessage = "Check-out date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Check-Out Date")]
        public DateTime CheckOutDate { get; set; }

        // Total charge = (nights) × room price; computed at creation
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        // Timestamp when the booking record was created
        [Display(Name = "Booked On")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ── Navigation properties ────────────────────────
        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [ForeignKey("RoomId")]
        public Room? Room { get; set; }
    }
}
