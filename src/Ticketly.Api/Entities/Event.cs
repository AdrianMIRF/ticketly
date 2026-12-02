using System.ComponentModel.DataAnnotations;

namespace Ticketly.Api.Entities
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TimestampAttribute Date { get; set; } = null!;
        public int VenueID { get; set; }
        public Venue Venue { get; set; } = null!;
        public List<EventSectionPrice> EventSectionPrices { get; set; } = [];
        public List<Booking> Bookings { get; set; } = [];
        public List<BookingSeat> BookingSeat { get; set; } = [];

    }
}
