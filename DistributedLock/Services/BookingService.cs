using DistributedLock.Repositories.Interfaces;
using DistributedLock.Services.Interfaces;

namespace DistributedLock.Services;

public class BookingService : IBookingService
{
    private readonly IDistributedLockService _lockService;
    private readonly IBookingRepository _bookingRepository;
    
    public BookingService(IDistributedLockService lockService, IBookingRepository bookingRepository)
    {
        _lockService = lockService;
        _bookingRepository = bookingRepository;
    }

    public async Task<(bool IsSuccess, string Message)> CreateBookingAsync(int seatId, string customerName)
    {
        using(var lockHandle = await _lockService.LockAsync("seat", seatId.ToString(), TimeSpan.FromSeconds(10)))
        {
            if (!lockHandle.IsAcquired)
            {
                return (false, "Could not acquire lock, please try again.");
            }

            try
            {
                bool isAlreadyBooked = await _bookingRepository.IsSeatBookedAsync(seatId);
            
                if (isAlreadyBooked)
                {
                    return (false, "Seat is already booked.");
                }

                var booking = new Models.Booking
                {
                    SeatId = seatId,
                    CustomerName = customerName,
                    CreatedAt = DateTime.UtcNow
                };

                await _bookingRepository.AddBookingAsync(booking);
            
                await _bookingRepository.SaveChangesAsync();

                return (true, "Booking created successfully.");
            }
            catch (Exception e)
            {
                //Logging 
                return (false, e.Message);
            }
            
        }
    }
}