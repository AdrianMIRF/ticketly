//A venue (concert hall, theatre) has a name, a city and an address.
//class Venue {int Id; string Name; string City; string Address}

## Venue
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Name       |text      |required       |
|City       |text      |required       |
|Address    |text      |required       |


//A venue has seats. Each seat has a section, a row and a number (for example Balcony, row C, seat 12). The same seat can't exist //twice in the same venue.
//class Seat {int Id; string Section; int Row; int Number; int Price; int VenueId}

## Seat
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Row        |text      |required       |
|Number     |integer      |required       |
|SectionId    |integer     |FK + Section.Id  |

//A section needs to be a real thing with an Id. So sections get their own table, and seats belong to a section

## Section
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|VenueId    |integer     |FK + Venue.Id  |
|Name       |text        |required       |

//An event (concert, play) takes place at one venue, at a specific date and time. It has a name and a description. A venue hosts //many events over time.
//class Event {int Id; string Name; string Description; string Date; int EventId; int PricePerSeat}

## Event
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Name       |text      |required       |
|Description|text      |required       |
|Date       |timestamptz      |required       |
|VenueId    |integer     |FK + Venue.Id  |


//Prices are set per event. The same seat can cost different amounts at different events.
//class Price {int Id; int Price; string EventId}

## EventSectionPrices
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Price      |numeric(10,2)     |required       |
|EventId    |integer     |FK + Event.Id  |
|SectionId  |integer     |FK + Section.Id  |

//A user has a name, an email (unique) and a password (stored securely, never as plain text).
//class User {int Id; string Name; string Email; string Password}

## User
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Name       |text        |required       |
|Email      |text        |required, unique         |
|PasswordHash   |text    |required       |

//A booking has a status: Pending (seats held for 10 minutes), Confirmed or Cancelled, plus when it was created.
//A user makes a booking for an event. One booking can contain several seats.
//class Booking {int Id; string Status; string CreatedDate; int UserID; int EventID}

## Booking
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Status     |text      |required       |
|CreatedAt  |timestamptz      |required       |
|UserID     |integer     |FK + User.Id   |
|EventID    |integer     |FK + Event.Id  |

//One booking has many seats, and one seat appears in many bookings over time (different events). A column can hold only one //value, so you add a junction table where each row means "this seat is in this booking"

## BookingSeats
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|BookingId  |integer     |FK + Booking.Id|
|SeatId     |integer     |FK + Seat.Id   |
|EventID    |integer     |FK + Event.Id  |
|Price      |numeric(10,2)     |required       |


## Constraints
- Seats: unique (SectionId, Row, Number). The same seat can't exist twice in a section.
- BookingSeats: unique (EventId, SeatId). A seat can be sold only once per event.
- Users: unique (Email).

## Relationships
- Venue 1 → many Sections
- Section 1 → many Seats
- Venue 1 → many Events
- Event 1 -> many EventSectionPrices
- Event 1 -> many Booking
- Event 1 -> many BookingSeats
- Section 1 -> many EventSectionPrices
- User 1 -> many Booking
- Booking 1 -> many BookingSeats
- Seat 1 -> many BookingSeats
- Bookings ↔ Seats: many-to-many via BookingSeats
- Events ↔ Sections: many-to-many via EventSectionPrices


## Rule 8: no double booking
A seat is sold for an event when a BookingSeats row exists for (EventId, SeatId).
The unique constraint on these two columns makes the database reject a second
booking of the same seat for the same event, even when two requests arrive at
the same time.









