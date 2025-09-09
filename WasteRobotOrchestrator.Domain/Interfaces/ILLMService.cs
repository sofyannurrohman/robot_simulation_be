using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace WasteRobotOrchestrator.Domain.Interfaces;

public interface ILLMService
{
    Task<List<string>> GenerateActionSequenceAsync(
    string classification,
    double confidence,
    string description,
    string robotId,
    CancellationToken ct = default);
}