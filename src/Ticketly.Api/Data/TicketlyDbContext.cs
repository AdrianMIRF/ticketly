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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Rule 2: the same seat can't exist twice in a section
        modelBuilder.Entity<Seat>()
            .HasIndex(s => new { s.SectionId, s.Row, s.Number })
            .IsUnique();
        modelBuilder.Entity<BookingSeat>()
            .HasIndex(s => new { s.EventID, s.SeatID})
            .IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(s => new { s.Email })
            .IsUnique();
    }
}