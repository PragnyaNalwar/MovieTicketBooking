using CineReserve.Api.Data;
using CineReserve.Api.DTOs;
using CineReserve.Api.Entities;
using CineReserve.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Services;

public class ShowtimeService : IShowtimeService
{
    private readonly AppDbContext _context;

    public ShowtimeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ShowtimeResponseDto>> GetAllAsync()
    {
        return await _context.Showtimes
            .AsNoTracking()
            .Include(s => s.Movie)
            .Select(s => MapToResponse(s))
            .ToListAsync();
    }

    public async Task<IEnumerable<ShowtimeResponseDto>> GetByMovieIdAsync(int movieId)
    {
        return await _context.Showtimes
            .AsNoTracking()
            .Include(s => s.Movie)
            .Where(s => s.MovieId == movieId)
            .Select(s => MapToResponse(s))
            .ToListAsync();
    }

    public async Task<ShowtimeResponseDto> CreateAsync(ShowtimeDto dto)
    {
        var movieExists = await _context.Movies.AnyAsync(m => m.Id == dto.MovieId);
        if (!movieExists)
            throw new KeyNotFoundException($"Movie with Id {dto.MovieId} not found.");

        var showtime = new Showtime
        {
            MovieId = dto.MovieId,
            ShowDate = dto.ShowDate,
            StartTime = dto.StartTime,
            HallName = dto.HallName,
            BasePrice = dto.BasePrice,
            CreatedAt = DateTime.UtcNow
        };

        _context.Showtimes.Add(showtime);
        await _context.SaveChangesAsync();

        // Reload with movie
        await _context.Entry(showtime).Reference(s => s.Movie).LoadAsync();
        return MapToResponse(showtime);
    }

    public async Task<ShowtimeResponseDto?> UpdateAsync(int id, ShowtimeDto dto)
    {
        var showtime = await _context.Showtimes.Include(s => s.Movie).FirstOrDefaultAsync(s => s.Id == id);
        if (showtime is null) return null;

        showtime.MovieId = dto.MovieId;
        showtime.ShowDate = dto.ShowDate;
        showtime.StartTime = dto.StartTime;
        showtime.HallName = dto.HallName;
        showtime.BasePrice = dto.BasePrice;

        await _context.SaveChangesAsync();
        return MapToResponse(showtime);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var showtime = await _context.Showtimes.FindAsync(id);
        if (showtime is null) return false;

        _context.Showtimes.Remove(showtime);
        await _context.SaveChangesAsync();
        return true;
    }

    private static ShowtimeResponseDto MapToResponse(Showtime s) => new()
    {
        Id = s.Id,
        MovieId = s.MovieId,
        MovieTitle = s.Movie?.Title ?? string.Empty,
        ShowDate = s.ShowDate,
        StartTime = s.StartTime,
        HallName = s.HallName,
        BasePrice = s.BasePrice,
        CreatedAt = s.CreatedAt
    };
}