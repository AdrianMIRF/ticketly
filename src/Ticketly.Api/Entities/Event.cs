using System.ComponentModel.DataAnnotations;

namespace Ticketly.Api.Entities
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } 
        public int VenueId { get; set; }
        public Venue Venue { get; set; } = null!;
        public List<EventSectionPrice> EventSectionPrices { get; set; } = [];
        public List<Booking> Bookings { get; set; } = [];
        public List<BookingSeat> BookingSeats { get; set; } = [];

    }
}
