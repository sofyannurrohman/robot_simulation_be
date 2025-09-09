using WasteRobotOrchestrator.Domain.ValueObjects;

namespace WasteRobotOrchestrator.Domain.Interfaces.Services
{
    public interface IImageClassificationService
    {
        Task<ClassificationResult> ClassifyImageAsync(string imageBase64);
    }
}