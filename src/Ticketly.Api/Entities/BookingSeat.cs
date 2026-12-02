namespace Ticketly.Api.Entities
{
    public class BookingSeat
    {
        public int Id { get; set; }
        public float Price { get; set; }
        public int BookingID { get; set; }
        public Booking Booking { get; set; } = null!;
        public int SeatID { get; set; }
        public Seat Seat { get; set; } = null!;
        public int EventID { get; set; }
        public Event Event { get; set; } = null!;
    }
}