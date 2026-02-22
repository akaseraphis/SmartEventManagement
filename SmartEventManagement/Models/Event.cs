using System.ComponentModel.DataAnnotations;
using SmartEventManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace SmartEventSystem.Models
{
    public class Event
    {
        public int EventId { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? Category { get; set; }

        public DateTime Date { get; set; }

        public string? Location { get; set; }

        [Precision(18, 2)]
        public decimal Price { get; set; }

        public int TotalSeats { get; set; }

        public int AvailableSeats { get; set; }

        public string? Description { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
