using CineReserve.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.Api.Controllers;

[ApiController]
[Route("api/seats")]
public class SeatsController : ControllerBase
{
    private readonly ISeatService _seatService;

    public SeatsController(ISeatService seatService)
    {
        _seatService = seatService;
    }

    /// <summary>Get full seat layout with availability for a show (public)</summary>
    [HttpGet("show/{showId:int}")]
    public async Task<IActionResult> GetLayout(int showId)
    {
        var layout = await _seatService.GetSeatLayoutAsync(showId);
        return Ok(layout);
    }
}