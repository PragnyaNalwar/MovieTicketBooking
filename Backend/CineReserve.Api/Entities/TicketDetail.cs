namespace CineReserve.Api.Entities;

public class TicketDetail
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int ShowtimeId { get; set; }
    public string RowNumber { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public decimal Price { get; set; }

    // Navigation
    public Booking Booking { get; set; } = null!;
    public Showtime Showtime { get; set; } = null!;
}