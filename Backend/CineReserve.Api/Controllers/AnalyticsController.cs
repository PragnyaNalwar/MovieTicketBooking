using CineReserve.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.Api.Controllers;

[ApiController]
[Route("api/analytics")]
[Authorize(Roles = "Admin")]
public class AnalyticsController : ControllerBase
{
    private readonly AnalyticsService _analyticsService;

    public AnalyticsController(AnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    /// <summary>Get occupancy % and revenue per movie (Admin only)</summary>
    [HttpGet("movies")]
    public async Task<IActionResult> GetMovieAnalytics()
    {
        var data = await _analyticsService.GetMovieAnalyticsAsync();
        return Ok(data);
    }
}