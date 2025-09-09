using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WasteRobotOrchestrator.Domain.Entities;

namespace WasteRobotOrchestrator.Domain.Interfaces.Repositories
{
    public interface IRobotOperationRepository
    {
        Task<RobotOperation> GetByIdAsync(int id);
        Task<List<RobotOperation>> GetAllAsync();
        Task<List<RobotOperation>> GetByRobotIdAsync(string robotId);
        Task<List<RobotOperation>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<RobotOperation>> GetByClassificationAsync(string classification);
        Task AddAsync(RobotOperation operation);
        Task UpdateAsync(RobotOperation operation);
        Task DeleteAsync(int id);
        
        // Analytics queries
        Task<int> GetTotalOperationsAsync();
        Task<int> GetSuccessfulOperationsAsync();
        Task<double> GetAverageConfidenceAsync();
        Task<Dictionary<string, int>> GetOperationsByClassificationAsync();
        Task<Dictionary<string, int>> GetOperationsByRobotAsync();
    }
}