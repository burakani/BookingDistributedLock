namespace DistributedLock.Models;
using System.ComponentModel.DataAnnotations;

public class Booking
{
    public int Id { get; set; }
    
    public int SeatId { get; set; }
    
    [MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}