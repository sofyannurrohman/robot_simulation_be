using MediatR;
using Microsoft.AspNetCore.Mvc;
using WasteRobotOrchestrator.Application.Features.RobotOperations.ProcessImage;

namespace WasteRobotOrchestrator.API.Controllers
{
    [ApiController]
    [Route("api/robot")]
    public class RobotController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<RobotController> _logger;

        public RobotController(IMediator mediator, ILogger<RobotController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("process-image")]
        public async Task<IActionResult> ProcessImage([FromBody] ProcessImageRequest request)
        {
            var command = new ProcessImageCommand(
                request.ImageBase64,
                request.ImageName,
                request.Description,
                request.RobotId);
                
            var result = await _mediator.Send(command);
            
            _logger.LogInformation("Sending to ROS - Classification: {Classification}, Actions: {ActionCount}", 
                result.Classification, result.ActionSequence.Count);
                
            return Ok(result);
        }
    }

    public record ProcessImageRequest(
        string ImageBase64,
        string ImageName,
        string Description,
        string RobotId);
}