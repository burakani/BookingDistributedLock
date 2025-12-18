namespace DistributedLock.Models;

public record CreateBookingRequest
{
    public int SeatId { get; set; }
    
    public string CustomerName { get; set; }
}