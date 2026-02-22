using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartEventSystem.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Event")]
        public int EventId { get; set; }

        public string? SeatType { get; set; }

        public int Quantity { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;

        public User? User { get; set; }
        public Event? Event { get; set; }
    }
}
