// ============================================================
//  Model: Admin
//  Represents an administrator account stored in the database.
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace GrandLuxeHotel.Models
{
    public class Admin
    {
        // Primary key
        public int AdminId { get; set; }

        // Admin username — must be unique and non-empty
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(100, ErrorMessage = "Username cannot exceed 100 characters.")]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        // BCrypt-hashed password — never stored in plain text
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(300)]
        public string Password { get; set; } = string.Empty;
    }
}
