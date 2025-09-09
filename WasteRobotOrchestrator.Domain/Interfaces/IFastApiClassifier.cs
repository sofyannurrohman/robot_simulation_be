using System.Threading;
using System.Threading.Tasks;

namespace WasteRobotOrchestrator.Domain.Interfaces;

public interface IFastApiClassifier
{
/// <summary>
/// Returns (label, confidence)
/// </summary>
Task<(string Label, double Confidence)> ClassifyAsync(string base64Image, CancellationToken ct = default);
}