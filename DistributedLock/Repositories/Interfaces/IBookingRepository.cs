namespace DistributedLock.Repositories.Interfaces;
using DistributedLock.Models;

public interface IBookingRepository
{
    Task<bool> IsSeatBookedAsync(int seatId);
    
    Task AddBookingAsync(Booking booking);
    
    Task SaveChangesAsync();
}