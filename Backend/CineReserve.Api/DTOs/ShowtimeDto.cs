namespace CineReserve.Api.DTOs;

public class ShowtimeDto
{
    public int MovieId { get; set; }
    public DateTime ShowDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public string HallName { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
}

public class ShowtimeResponseDto
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public string MovieTitle { get; set; } = string.Empty;
    public DateTime ShowDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public string HallName { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public DateTime CreatedAt { get; set; }
}