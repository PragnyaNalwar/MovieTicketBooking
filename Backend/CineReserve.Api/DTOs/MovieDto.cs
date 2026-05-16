namespace CineReserve.Api.DTOs;

public class MovieDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string Language { get; set; } = string.Empty;
    public string PosterUrl { get; set; } = string.Empty;
}

public class MovieResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string Language { get; set; } = string.Empty;
    public string PosterUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}