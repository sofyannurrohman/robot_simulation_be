using MediatR;
using Microsoft.AspNetCore.Mvc;
using WasteRobotOrchestrator.Application.Features.RobotOperations.Queries;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public DashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("operations")]
    public async Task<IActionResult> GetOperations(
        [FromQuery] string? robotId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string? classification = null)
    {
        var query = new GetRobotOperationsQuery
        {
            RobotId = robotId,
            StartDate = startDate,
            EndDate = endDate,
            Classification = classification
        };

        var operations = await _mediator.Send(query);
        return Ok(operations);
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _mediator.Send(new GetRobotOperationsStatsQuery());
        return Ok(stats);
    }
}