using DistributedLock.Models;
using DistributedLock.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DistributedLock.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    
    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }
    
    [HttpPost]
    [Route("create")]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest createBookingRequest)
    {
        var result = await _bookingService.CreateBookingAsync(createBookingRequest.SeatId, createBookingRequest.CustomerName);
        
        if (result.IsSuccess)
        {
            return Ok(new { message = result.Message });
        }
        
        return BadRequest(new { message = result.Message });
    }
}