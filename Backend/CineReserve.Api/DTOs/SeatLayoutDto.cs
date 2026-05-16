namespace CineReserve.Api.DTOs;

public class SeatLayoutDto
{
    public string RowNumber { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public string SeatType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // "Available" or "Sold"
}