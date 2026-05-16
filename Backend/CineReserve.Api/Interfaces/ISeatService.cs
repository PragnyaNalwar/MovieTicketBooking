using CineReserve.Api.DTOs;

namespace CineReserve.Api.Interfaces;

public interface ISeatService
{
    Task<IEnumerable<SeatLayoutDto>> GetSeatLayoutAsync(int showId);
}