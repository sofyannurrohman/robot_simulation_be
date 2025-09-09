namespace WasteRobotOrchestrator.Domain.ValueObjects
{
    public record ClassificationResult(string Label, double Confidence, string RosCommand, DateTime ClassifiedAt)
    {
        public static ClassificationResult CreateFallback() => 
            new ClassificationResult("unknown", 0.0, "move_to_unknown_bin", DateTime.UtcNow);
    }
}