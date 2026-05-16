using CineReserve.Api.DTOs;
using CineReserve.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.Api.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    /// <summary>Get all movies (public)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var movies = await _movieService.GetAllAsync();
        return Ok(movies);
    }

    /// <summary>Get movie by Id (public)</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var movie = await _movieService.GetByIdAsync(id);
        if (movie is null) return NotFound(new { message = $"Movie {id} not found." });
        return Ok(movie);
    }

    /// <summary>Create a new movie (Admin only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] MovieDto dto)
    {
        var movie = await _movieService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
    }

    /// <summary>Update a movie (Admin only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] MovieDto dto)
    {
        var movie = await _movieService.UpdateAsync(id, dto);
        if (movie is null) return NotFound(new { message = $"Movie {id} not found." });
        return Ok(movie);
    }

    /// <summary>Delete a movie (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _movieService.DeleteAsync(id);
        if (!result) return NotFound(new { message = $"Movie {id} not found." });
        return Ok(new { message = "Movie deleted successfully." });
    }
}