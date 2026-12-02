namespace Ticketly.Api.Entities
{
    public class EventSectionPrice
    {
        public int Id { get; set; }
        public float Price { get; set; }
        public int EventID { get; set; }
        public Event Event { get; set; } = null!;
        public int SectionID { get; set; }
        public Section Section { get; set; } = null!;
    }
}
