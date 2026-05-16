namespace CineReserve.Api.Entities;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ShowtimeId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime BookedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
    public Showtime Showtime { get; set; } = null!;
    public ICollection<TicketDetail> TicketDetails { get; set; } = new List<TicketDetail>();
}