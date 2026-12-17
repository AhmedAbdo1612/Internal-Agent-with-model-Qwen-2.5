using Api_Internal_Agent.Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api_Internal_Agent.Common.Data;

public class ApplicationDbContext(DbContextOptions options) :DbContext(options)
{

    public DbSet<ServiceItem> Services => Set<ServiceItem>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<ChatMessageEntity> ChatMessages => Set<ChatMessageEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ServiceItem>()
            .HasIndex(s => s.Code)
            .IsUnique();

        modelBuilder.Entity<Booking>()
            .HasIndex(b => b.BookingCode)
            .IsUnique();

        modelBuilder.Entity<ChatMessageEntity>()
            .HasIndex(m => new { m.SessionId, m.Id });
    }
}
