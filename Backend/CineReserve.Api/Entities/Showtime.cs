namespace CineReserve.Api.Entities;

public class Showtime
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public DateTime ShowDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public string HallName { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Movie Movie { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<TicketDetail> TicketDetails { get; set; } = new List<TicketDetail>();
}