using Microsoft.AspNetCore.Mvc;
using WasteRobotOrchestrator.Domain.Interfaces.Services;

namespace WasteRobotOrchestrator.API.Controllers
{
    [ApiController]
    [Route("api/debug")]
    public class DebugController : ControllerBase
    {
        private readonly IImageClassificationService _classificationService;
        private readonly ILogger<DebugController> _logger;

        public DebugController(
            IImageClassificationService classificationService,
            ILogger<DebugController> logger)
        {
            _classificationService = classificationService;
            _logger = logger;
        }

        [HttpPost("classify-debug")]
        public async Task<IActionResult> ClassifyDebug([FromBody] DebugClassificationRequest request)
        {
            try
            {
                if (_classificationService is not Infrastructure.Services.FastApiImageClassificationService fastApiService)
                {
                    return BadRequest("Debug endpoint only available with FastAPI service");
                }

                var debugInfo = await fastApiService.GetDebugInfoAsync(request.ImageBase64);
                return Ok(debugInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting debug classification info");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        public record DebugClassificationRequest(string ImageBase64);
    }
}