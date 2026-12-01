using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RayTrace.Application.Features.Defects;

namespace RayTrace.Api.Controllers;

[ApiController]
[Route("api/defects")]
[Authorize(Roles = "Admin")]
public sealed class DefectsController(
    ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        return Ok(await sender.Send(new GetDefectsQuery(), ct));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken ct)
    {
        var defect = await sender.Send(new GetDefectByIdQuery(id), ct);
        if (defect is null)
        {
            return NotFound();
        }

        return Ok(defect);
    }
}
