using MediatR;

namespace WasteRobotOrchestrator.Application.Features.RobotOperations.Queries
{
    public class GetRobotOperationsStatsQuery : IRequest<RobotOperationsStatsResponse>
    {
    }

    public class RobotOperationsStatsResponse
    {
        public int TotalOperations { get; set; }
        public int SuccessfulOperations { get; set; }
        public double SuccessRate { get; set; }
        public double AverageConfidence { get; set; }
        public Dictionary<string, int> OperationsByClassification { get; set; }
        public Dictionary<string, int> OperationsByRobot { get; set; }
        public TimeSpan AverageProcessingTime { get; set; }
    }
}