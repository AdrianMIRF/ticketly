namespace Ticketly.Api.Entities
{
    public class BookingSeat
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;
        public int SeatId { get; set; }
        public Seat Seat { get; set; } = null!;
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;
    }
}