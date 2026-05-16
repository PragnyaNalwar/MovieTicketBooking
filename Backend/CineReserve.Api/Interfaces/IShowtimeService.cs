using CineReserve.Api.DTOs;

namespace CineReserve.Api.Interfaces;

public interface IShowtimeService
{
    Task<IEnumerable<ShowtimeResponseDto>> GetAllAsync();
    Task<IEnumerable<ShowtimeResponseDto>> GetByMovieIdAsync(int movieId);
    Task<ShowtimeResponseDto> CreateAsync(ShowtimeDto dto);
    Task<ShowtimeResponseDto?> UpdateAsync(int id, ShowtimeDto dto);
    Task<bool> DeleteAsync(int id);
}