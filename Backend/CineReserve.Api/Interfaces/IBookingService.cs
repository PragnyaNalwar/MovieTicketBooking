using CineReserve.Api.DTOs;

namespace CineReserve.Api.Interfaces;

public interface IBookingService
{
    Task<BookingResponseDto> BookSeatsAsync(int userId, BookingRequestDto dto);
}