using CineReserve.Api.DTOs;
using CineReserve.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.Api.Controllers;

[ApiController]
[Route("api/shows")]
public class ShowtimesController : ControllerBase
{
    private readonly IShowtimeService _showtimeService;

    public ShowtimesController(IShowtimeService showtimeService)
    {
        _showtimeService = showtimeService;
    }

    /// <summary>Get all showtimes (public)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var shows = await _showtimeService.GetAllAsync();
        return Ok(shows);
    }

    /// <summary>Get showtimes for a movie (public)</summary>
    [HttpGet("movie/{movieId:int}")]
    public async Task<IActionResult> GetByMovie(int movieId)
    {
        var shows = await _showtimeService.GetByMovieIdAsync(movieId);
        return Ok(shows);
    }

    /// <summary>Create a showtime (Admin only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] ShowtimeDto dto)
    {
        var show = await _showtimeService.CreateAsync(dto);
        return Ok(show);
    }

    /// <summary>Update a showtime (Admin only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] ShowtimeDto dto)
    {
        var show = await _showtimeService.UpdateAsync(id, dto);
        if (show is null) return NotFound(new { message = $"Showtime {id} not found." });
        return Ok(show);
    }

    /// <summary>Delete a showtime (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _showtimeService.DeleteAsync(id);
        if (!result) return NotFound(new { message = $"Showtime {id} not found." });
        return Ok(new { message = "Showtime deleted successfully." });
    }
}