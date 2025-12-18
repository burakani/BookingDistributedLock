using Microsoft.EntityFrameworkCore;

namespace DistributedLock.Repositories;
using DistributedLock.Repositories.Interfaces;
using DistributedLock.Models;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _dbContext;
    
    public BookingRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<bool> IsSeatBookedAsync(int seatId)
    {
        return await _dbContext.Bookings.AnyAsync(b => b.SeatId == seatId);
    }

    public async Task AddBookingAsync(Booking booking)
    {
        await _dbContext.Bookings.AddAsync(booking); 
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}