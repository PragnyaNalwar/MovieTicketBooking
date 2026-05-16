using CineReserve.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Api.Services;

/// <summary>
/// Analytics: Occupancy % and Revenue per Movie
/// </summary>
public class AnalyticsService
{
    private readonly AppDbContext _context;
    private const int TotalSeats = 80; // 8 rows × 10 cols

    public AnalyticsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<object>> GetMovieAnalyticsAsync()
    {
        var result = await _context.Showtimes
            .Include(s => s.Movie)
            .Include(s => s.TicketDetails)
            .GroupBy(s => new { s.MovieId, s.Movie.Title })
            .Select(g => new
            {
                MovieId = g.Key.MovieId,
                MovieTitle = g.Key.Title,
                TotalRevenue = g.SelectMany(s => s.TicketDetails).Sum(t => (decimal?)t.Price) ?? 0,
                TotalTicketsSold = g.SelectMany(s => s.TicketDetails).Count(),
                TotalShowtimes = g.Count(),
                OccupancyPercentage = g.Count() == 0 ? 0 :
                    Math.Round(
                        (double)g.SelectMany(s => s.TicketDetails).Count()
                        / (g.Count() * TotalSeats) * 100, 2)
            })
            .ToListAsync();

        return result.Cast<object>().ToList();
    }
}