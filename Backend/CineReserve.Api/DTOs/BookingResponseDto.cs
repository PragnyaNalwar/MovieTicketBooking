namespace CineReserve.Api.DTOs;

public class BookingResponseDto
{
    public int BookingId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    public string MovieTitle { get; set; } = string.Empty;
    public DateTime ShowDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public string HallName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal RemainingBalance { get; set; }
    public List<TicketDetailResponseDto> Tickets { get; set; } = new();
}

public class TicketDetailResponseDto
{
    public string RowNumber { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public string SeatType { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal CreditBalance { get; set; }
}