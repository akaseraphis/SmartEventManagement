using System.ComponentModel.DataAnnotations;
using SmartEventManagement.Models;

namespace SmartEventSystem.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string? FullName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }

        public string Role { get; set; } = "Member";

        public string? Preferences { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
