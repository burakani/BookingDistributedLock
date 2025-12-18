namespace DistributedLock.Services.Interfaces;

public interface IBookingService
{
    Task<(bool IsSuccess, string Message)> CreateBookingAsync(int seatId, string customerName);
}