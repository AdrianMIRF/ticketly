namespace Ticketly.Api.Entities
{
    public class Section
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int VenueID { get; set; }
        public Venue Venue { get; set; } = null!;
        public List<Seat> Seats { get; set; } = [];
    }
}
