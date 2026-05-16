namespace CineReserve.Api.DTOs;

public class BookingRequestDto
{
    public int ShowtimeId { get; set; }
    public List<SeatSelectionDto> Seats { get; set; } = new();
}