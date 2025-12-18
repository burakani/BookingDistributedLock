namespace DistributedLock.Models;

using System.ComponentModel.DataAnnotations;

public class Seat
{
    public int Id { get; set; }
    
    [MaxLength (10)]
    public string SeatNumber { get; set; } = string.Empty;
    
    public DateTime? BookingDate { get; set; } 
}