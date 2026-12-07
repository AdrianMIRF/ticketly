using Ticketly.Api.Entities;

namespace Ticketly.Api.Data
{
    public static class DbSeeder
    {
        public static void Seed(TicketlyDbContext context)
        {
            //Prevent run on every database update, seed only an empty database, this is for dev only
            if(context.Venues.Any())
            {
                return;
            }

            string[] letterRows = ["A", "B", "C", "D", "E", "F", "G", "H", "I", "J"];
            string[] numberRows = ["1", "2", "3", "4", "5"];

            //Add venues
            var stadium = CreateVenue("National Stadium", "Cluj", "str Fagului, nr 33", 35, letterRows, 100);
            var theather = CreateVenue("National Theather", "Bucharest", "str Dorobanti, nr 49", 10, letterRows, 20);
            var cinema = CreateVenue("Cinema", "Arad", "str Nasaudului, nr 10", 5, numberRows, 20);

            //Add events
            //Ramstein event
            var ramstein = new Event
            {
                Name = "Ramstein concert",
                Description = "Rock concert",
                Date = new DateTime(2001, 9, 13, 19, 0, 0, DateTimeKind.Utc),
                Venue = stadium
            };

            //Add prices per event at venue per section
            AddPrices(ramstein, stadium, 1, 11, 100m);
            AddPrices(ramstein, stadium, 15, 20, 75m);
            AddPrices(ramstein, stadium, 21, 35, 50m);

            //MidSummer Night event
            var midSummerNight = new Event
            {
                Name = "MidSummer Night",
                Description = "Theather play",
                Date = new DateTime(2020, 2, 15, 20, 0, 0, DateTimeKind.Utc),
                Venue = theather
            };

            //Add prices per event at venue per section
            AddPrices(midSummerNight, theather, 1, 3, 30m);
            AddPrices(midSummerNight, theather, 4, 7, 20m);
            AddPrices(midSummerNight, theather, 8, 10, 10m);

            //Killer Instinct event
            var killerInstinct = new Event
            {
                Name = "Killer Instinct",
                Description = "Cinema movie",
                Date = new DateTime(2023, 4, 22, 18, 30, 0, DateTimeKind.Utc),
                Venue = cinema
            };

            //Add prices per event at venue per section
            AddPrices(killerInstinct, cinema, 1, 5, 15m);

            //Save changes
            context.Venues.AddRange(stadium, theather, cinema);
            context.Events.AddRange(ramstein, midSummerNight, killerInstinct);
            context.SaveChanges();
        }

        private static void AddPrices(Event eventRef, Venue venueName, int sectionStart, int sectionEnd, decimal price)
        {
            for (int i = 0; i < venueName.Sections.Count; i++)
            {
                int sectonIndex = int.Parse(venueName.Sections[i].Name);
                if (sectonIndex >= sectionStart && sectonIndex<= sectionEnd)
                {
                    eventRef.EventSectionPrices.Add(new EventSectionPrice
                    {
                        Price = price,
                        Event = eventRef,
                        Section = venueName.Sections[i]
                    });
                }
            }
        }

        private static Venue CreateVenue(string name, string city, string address, int sectionCount, string[] rows, int seatsPerRow)
        {
            var venue = new Venue
            {
                Name = name,
                City = city,
                Address  = address
            };

            //venues has xx sections
            //section has xx rows
            //row has xx seats
            for (int i = 0; i < sectionCount; i++)
            {
                var section = new Section
                {
                    Name = (i + 1).ToString()
                };

                for (int j = 0; j < rows.Length; j++)
                {
                    for (int x = 0; x < seatsPerRow; x++)
                    {
                        var seat = new Seat
                        {
                            Row = rows[j],
                            Number = x + 1,
                            Section = section
                        };

                        section.Seats.Add(seat);
                    }
                }

                venue.Sections.Add(section);
            }

            return venue;
        }
    }
}
