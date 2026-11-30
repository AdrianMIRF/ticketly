//A venue (concert hall, theatre) has a name, a city and an address.
class Venue {int Id; string Name; string City; string Address}

## Venue
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Name       |string      |required       |
|City       |string      |required       |
|Address    |string      |required       |


//A venue has seats. Each seat has a section, a row and a number (for example Balcony, row C, seat 12). The same seat can't exist twice in the same venue.
class Seat {int Id; string Section; int Row; int Number; int Price; int SeatId}

## Seat
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Section    |string      |required       |
|Row        |string      |required       |
|Number     |string      |required       |
|Price      |integer     |FK + Prices.Price|
|SeatId     |integer     |FK + Venue.Id  |

//An event (concert, play) takes place at one venue, at a specific date and time. It has a name and a description. A venue hosts many events over time.
class Event {int Id; string Venue; string Name; string Description; string Date; int EventId; int PricePerSeat}

## Event
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Venue      |string      |required       |
|Name       |string      |required       |
|Description|string      |required       |
|Date       |string      |required       |
|EventId    |integer     |FK + Venue.Id  |
|PricePerSeat|integer    |required       |


//Prices are set per event. The same seat can cost different amounts at different events.
class Price {int Id; int Price; string EventId}

## Prices
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Price      |integer     |FK + Event.PricePerSeat|
|EventId    |integer     |FK + Event.Id  |

//A user has a name, an email (unique) and a password (stored securely, never as plain text).
class User {int Id; string Name; string Email; string Password}

## User
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Name       |string      |required       |
|Email      |string      |required       |
|Password   |string      |required       |

//A booking has a status: Pending (seats held for 10 minutes), Confirmed or Cancelled, plus when it was created.
//A user makes a booking for an event. One booking can contain several seats.
class Booking {int Id; string Status; string CreatedDate; int UserID; int EventID}

## Booking
|Column     |Type        |Notes          |
|-----------|------------|---------------|
|Id         |integer     |PK             |
|Status     |string      |required       |
|CreatedDate|string      |required       |
|UserID     |integer     |FK + User.Id   |
|EventID    |integer     |FK + Event.Id  |























