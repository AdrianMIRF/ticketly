using System.ComponentModel.DataAnnotations;

namespace Ticketly.Api.Entities
{
    public class Booking
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty;
        public TimestampAttribute CreatedAt { get; set; } = null!;
        public int EventID { get; set; }
        public Event Event { get; set; } = null!;
        public int UserID { get; set; }
        public User User { get; set; } = null!;
        public List<BookingSeat> BookingSeats { get; set; } = [];
    }
}
