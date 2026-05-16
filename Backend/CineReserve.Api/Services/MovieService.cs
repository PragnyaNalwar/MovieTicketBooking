using CineReserve.Api.Data;
using CineReserve.Api.DTOs;
using CineReserve.Api.Entities;
using CineReserve.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Services;

public class MovieService : IMovieService
{
    private readonly AppDbContext _context;

    public MovieService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MovieResponseDto>> GetAllAsync()
    {
        return await _context.Movies
            .AsNoTracking()
            .Select(m => MapToResponse(m))
            .ToListAsync();
    }

    public async Task<MovieResponseDto?> GetByIdAsync(int id)
    {
        var movie = await _context.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        return movie is null ? null : MapToResponse(movie);
    }

    public async Task<MovieResponseDto> CreateAsync(MovieDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            Description = dto.Description,
            DurationMinutes = dto.DurationMinutes,
            Language = dto.Language,
            PosterUrl = dto.PosterUrl,
            CreatedAt = DateTime.UtcNow
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return MapToResponse(movie);
    }

    public async Task<MovieResponseDto?> UpdateAsync(int id, MovieDto dto)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie is null) return null;

        movie.Title = dto.Title;
        movie.Description = dto.Description;
        movie.DurationMinutes = dto.DurationMinutes;
        movie.Language = dto.Language;
        movie.PosterUrl = dto.PosterUrl;

        await _context.SaveChangesAsync();
        return MapToResponse(movie);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie is null) return false;

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return true;
    }

    private static MovieResponseDto MapToResponse(Movie m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Description = m.Description,
        DurationMinutes = m.DurationMinutes,
        Language = m.Language,
        PosterUrl = m.PosterUrl,
        CreatedAt = m.CreatedAt
    };
}