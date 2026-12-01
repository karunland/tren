using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RayTrace.Application.Features.Gps;
using RayTrace.Application.Features.Rail;

namespace RayTrace.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize(Roles = "Admin")]
public sealed class TelemetryController(
    ISender sender) : ControllerBase
{
    [HttpGet("gps/latest")]
    public async Task<IActionResult> GetLatestGps([FromQuery] int count = 50, CancellationToken ct = default)
    {
        return Ok(await sender.Send(new GetLatestGpsQuery(count), ct));
    }

    [HttpGet("rail/latest")]
    public async Task<IActionResult> GetLatestRail([FromQuery] int count = 50, CancellationToken ct = default)
    {
        return Ok(await sender.Send(new GetLatestRailQuery(count), ct));
    }
}
