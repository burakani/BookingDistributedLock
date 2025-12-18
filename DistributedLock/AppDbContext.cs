namespace DistributedLock;

using Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Seat> Seats { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Seat>().HasIndex(s => s.SeatNumber).IsUnique();
        
        var seeds = new List<Seat>();
        for (int i = 1; i <= 10; i++)
        {
            seeds.Add(new Seat { Id = i, SeatNumber = $"A{i}" });
        }
        
        modelBuilder.Entity<Seat>().HasData(seeds);
    }
}