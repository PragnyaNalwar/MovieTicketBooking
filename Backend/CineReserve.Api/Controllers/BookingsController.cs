using CineReserve.Api.DTOs;
using CineReserve.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CineReserve.Api.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize] // All booking endpoints require authentication
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>Book seats for a showtime</summary>
    [HttpPost]
    public async Task<IActionResult> Book([FromBody] BookingRequestDto dto)
    {
        // Extract userId from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Invalid token." });

        var result = await _bookingService.BookSeatsAsync(userId, dto);
        return Ok(result);
    }
}