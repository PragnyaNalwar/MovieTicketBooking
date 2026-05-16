using CineReserve.Api.Data;
using CineReserve.Api.DTOs;
using CineReserve.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Services;

public class SeatService : ISeatService
{
    private readonly AppDbContext _context;

    public SeatService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SeatLayoutDto>> GetSeatLayoutAsync(int showId)
    {
        // Validate showtime exists
        var showtimeExists = await _context.Showtimes.AnyAsync(s => s.Id == showId);
        if (!showtimeExists)
            throw new KeyNotFoundException($"Showtime with Id {showId} not found.");

        // Load all master seats
        var allSeats = await _context.Seats.AsNoTracking().ToListAsync();

        // Load already booked seats for this showtime
        var bookedSeats = await _context.TicketDetails
            .AsNoTracking()
            .Where(t => t.ShowtimeId == showId)
            .Select(t => new { t.RowNumber, t.SeatNumber })
            .ToListAsync();

        var bookedSet = bookedSeats
            .Select(b => $"{b.RowNumber}-{b.SeatNumber}")
            .ToHashSet();

        // Build layout response
        return allSeats
            .OrderBy(s => s.RowNumber)
            .ThenBy(s => s.SeatNumber)
            .Select(s => new SeatLayoutDto
            {
                RowNumber = s.RowNumber,
                SeatNumber = s.SeatNumber,
                SeatType = s.SeatType,
                Status = bookedSet.Contains($"{s.RowNumber}-{s.SeatNumber}") ? "Sold" : "Available"
            })
            .ToList();
    }
}