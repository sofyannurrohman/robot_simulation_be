using MediatR;

namespace WasteRobotOrchestrator.Application.Features.RobotOperations.ProcessImage
{
    public record ProcessImageCommand(
        string ImageBase64,
        string ImageName,
        string Description,
        string RobotId) : IRequest<ProcessImageResponse>;
}