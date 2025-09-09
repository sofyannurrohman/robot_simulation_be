namespace WasteRobotOrchestrator.Application.Features.RobotOperations.ProcessImage
{
    public record ProcessImageResponse(
        string Classification,
        double Confidence,
        List<string> ActionSequence,
        string PrimaryAction,
        bool Success,
        string Message,
        string RosCommand);
}