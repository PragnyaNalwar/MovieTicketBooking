using CineReserve.Api.DTOs;

namespace CineReserve.Api.Interfaces;

public interface IMovieService
{
    Task<IEnumerable<MovieResponseDto>> GetAllAsync();
    Task<MovieResponseDto?> GetByIdAsync(int id);
    Task<MovieResponseDto> CreateAsync(MovieDto dto);
    Task<MovieResponseDto?> UpdateAsync(int id, MovieDto dto);
    Task<bool> DeleteAsync(int id);
}