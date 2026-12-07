using Microsoft.EntityFrameworkCore;
using Ticketly.Api.Entities;

namespace Ticketly.Api.Data;

public class TicketlyDbContext : DbContext
{
    public TicketlyDbContext(DbContextOptions<TicketlyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventSectionPrice> EventSectionPrices => Set<EventSectionPrice>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingSeat> BookingSeats => Set<BookingSeat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Rule 2: the same seat can't exist twice in a section
        modelBuilder.Entity<Seat>()
            .HasIndex(s => new { s.SectionId, s.Row, s.Number })
            .IsUnique();
        modelBuilder.Entity<BookingSeat>()
            .HasIndex(s => new { s.EventId, s.SeatId})
            .IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(s => new { s.Email })
            .IsUnique();

        modelBuilder.Entity<EventSectionPrice>()
            .Property(p => p.Price)
            .HasPrecision(10, 2);
        modelBuilder.Entity<BookingSeat>()
            .Property(bs => bs.Price)
            .HasPrecision(10, 2);

        // Never delete booking by deleting the user, event or seat they point to
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Event)
            .WithMany(e => e.Bookings)
            .HasForeignKey(b => b.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookingSeat>()
            .HasOne(bs => bs.Event)
            .WithMany(e => e.BookingSeats)
            .HasForeignKey(bs => bs.EventId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookingSeat>()
            .HasOne(bs => bs.Seat)
            .WithMany()
            .HasForeignKey(bs => bs.SeatId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}