using WasteRobotOrchestrator.Domain.ValueObjects;

namespace WasteRobotOrchestrator.Domain.Interfaces.Services
{
    public interface IActionSequenceService
    {
        Task<ActionSequence> GenerateActionSequenceAsync(
            string classification, 
            double confidence, 
            string description, 
            string robotId);
    }
}