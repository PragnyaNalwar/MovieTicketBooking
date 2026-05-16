namespace CineReserve.Api.Entities;

public class Seat
{
    public int Id { get; set; }
    public string RowNumber { get; set; } = string.Empty;  // A-H
    public int SeatNumber { get; set; }                     // 1-10
    public string SeatType { get; set; } = "Normal";       // Normal / VIP
}