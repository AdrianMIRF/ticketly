namespace Ticketly.Api.Entities
{
    public class EventSectionPrice
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;
        public int SectionId { get; set; }
        public Section Section { get; set; } = null!;
    }
}
