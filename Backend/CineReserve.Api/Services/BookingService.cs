using CineReserve.Api.Data;
using CineReserve.Api.DTOs;
using CineReserve.Api.Entities;
using CineReserve.Api.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CineReserve.Api.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;

    // VIP rows - these have premium pricing
    private static readonly string[] VipRows = { "G", "H" };
    private const decimal VipMultiplier = 1.5m;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BookingResponseDto> BookSeatsAsync(int userId, BookingRequestDto dto)
    {
        // ✅ Use Serializable isolation to prevent concurrent double-booking
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            // ─── Step 1: Load authenticated user ─────────────────────────
            var user = await _context.Users.FindAsync(userId)
                ?? throw new UnauthorizedAccessException("User not found.");

            // ─── Step 2: Load showtime ────────────────────────────────────
            var showtime = await _context.Showtimes
                .Include(s => s.Movie)
                .FirstOrDefaultAsync(s => s.Id == dto.ShowtimeId)
                ?? throw new KeyNotFoundException($"Showtime {dto.ShowtimeId} not found.");

            if (dto.Seats == null || dto.Seats.Count == 0)
                throw new InvalidOperationException("At least one seat must be selected.");

            // ─── Step 3: Check for duplicate seats in the request itself ──
            var distinctSeats = dto.Seats
                .Select(s => $"{s.RowNumber}-{s.SeatNumber}")
                .Distinct()
                .ToList();

            if (distinctSeats.Count != dto.Seats.Count)
                throw new InvalidOperationException("Duplicate seats in your request.");

            // ─── Step 4: Validate all requested seats exist in master ─────
            foreach (var seat in dto.Seats)
            {
                var exists = await _context.Seats
                    .AnyAsync(s => s.RowNumber == seat.RowNumber && s.SeatNumber == seat.SeatNumber);
                if (!exists)
                    throw new InvalidOperationException($"Seat {seat.RowNumber}{seat.SeatNumber} does not exist.");
            }

            // ─── Step 5: Check if any seat is already booked ─────────────
            foreach (var seat in dto.Seats)
            {
                var alreadyBooked = await _context.TicketDetails
                    .AnyAsync(t =>
                        t.ShowtimeId == dto.ShowtimeId &&
                        t.RowNumber == seat.RowNumber &&
                        t.SeatNumber == seat.SeatNumber);

                if (alreadyBooked)
                    throw new InvalidOperationException($"Seat {seat.RowNumber}{seat.SeatNumber} is already booked.");
            }

            // ─── Step 6: Calculate pricing ────────────────────────────────
            decimal totalAmount = 0;
            var ticketPrices = new List<(SeatSelectionDto Seat, decimal Price, string SeatType)>();

            foreach (var seat in dto.Seats)
            {
                bool isVip = VipRows.Contains(seat.RowNumber.ToUpper());
                decimal price = isVip ? showtime.BasePrice * VipMultiplier : showtime.BasePrice;
                string seatType = isVip ? "VIP" : "Normal";
                totalAmount += price;
                ticketPrices.Add((seat, price, seatType));
            }

            // ─── Step 7: Verify user balance ──────────────────────────────
            if (user.CreditBalance < totalAmount)
                throw new InvalidOperationException(
                    $"Insufficient balance. Required: {totalAmount}, Available: {user.CreditBalance}");

            // ─── Step 8: Deduct user balance ──────────────────────────────
            user.CreditBalance -= totalAmount;

            // ─── Step 9: Create Booking record ────────────────────────────
            var booking = new Booking
            {
                UserId = userId,
                ShowtimeId = dto.ShowtimeId,
                BookingReference = GenerateBookingReference(),
                TotalAmount = totalAmount,
                BookedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync(); // Save to get booking Id

            // ─── Step 10: Create TicketDetails ────────────────────────────
            var ticketDetails = ticketPrices.Select(tp => new TicketDetail
            {
                BookingId = booking.Id,
                ShowtimeId = dto.ShowtimeId,
                RowNumber = tp.Seat.RowNumber.ToUpper(),
                SeatNumber = tp.Seat.SeatNumber,
                Price = tp.Price
            }).ToList();

            _context.TicketDetails.AddRange(ticketDetails);
            await _context.SaveChangesAsync();

            // ─── Step 11: Commit transaction ──────────────────────────────
            await transaction.CommitAsync();

            // ─── Build response ───────────────────────────────────────────
            return new BookingResponseDto
            {
                BookingId = booking.Id,
                BookingReference = booking.BookingReference,
                MovieTitle = showtime.Movie.Title,
                ShowDate = showtime.ShowDate,
                StartTime = showtime.StartTime,
                HallName = showtime.HallName,
                TotalAmount = totalAmount,
                RemainingBalance = user.CreditBalance,
                Tickets = ticketPrices.Select(tp => new TicketDetailResponseDto
                {
                    RowNumber = tp.Seat.RowNumber.ToUpper(),
                    SeatNumber = tp.Seat.SeatNumber,
                    SeatType = tp.SeatType,
                    Price = tp.Price
                }).ToList()
            };
        }
        catch
        {
            // ─── Rollback on ANY failure ──────────────────────────────────
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Generates a unique booking reference like CR-2026-839201
    /// </summary>
    private static string GenerateBookingReference()
    {
        var year = DateTime.UtcNow.Year;
        var random = new Random().Next(100000, 999999);
        return $"CR-{year}-{random}";
    }
}