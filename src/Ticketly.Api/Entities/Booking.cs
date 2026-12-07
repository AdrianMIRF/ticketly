using System.ComponentModel.DataAnnotations;

namespace Ticketly.Api.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } 
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public List<BookingSeat> BookingSeats { get; set; } = [];
    }
}
