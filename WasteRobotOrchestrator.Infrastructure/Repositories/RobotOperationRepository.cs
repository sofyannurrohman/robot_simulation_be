using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WasteRobotOrchestrator.Domain.Entities;
using WasteRobotOrchestrator.Domain.Interfaces.Repositories;
using WasteRobotOrchestrator.Infrastructure.Data;

namespace WasteRobotOrchestrator.Infrastructure.Repositories
{
    public class RobotOperationRepository : IRobotOperationRepository
    {
        private readonly ApplicationDbContext _context;

        public RobotOperationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RobotOperation> GetByIdAsync(int id)
        {
            return await _context.RobotOperations.FindAsync(id);
        }

        public async Task<List<RobotOperation>> GetAllAsync()
        {
            return await _context.RobotOperations
                .OrderByDescending(o => o.StartedAt)
                .ToListAsync();
        }

        public async Task<List<RobotOperation>> GetByRobotIdAsync(string robotId)
        {
            return await _context.RobotOperations
                .Where(o => o.RobotId == robotId)
                .OrderByDescending(o => o.StartedAt)
                .ToListAsync();
        }

        public async Task<List<RobotOperation>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.RobotOperations
                .Where(o => o.StartedAt >= startDate && o.StartedAt <= endDate)
                .OrderByDescending(o => o.StartedAt)
                .ToListAsync();
        }

        public async Task<List<RobotOperation>> GetByClassificationAsync(string classification)
        {
            return await _context.RobotOperations
                .Where(o => o.Classification == classification)
                .OrderByDescending(o => o.StartedAt)
                .ToListAsync();
        }

        public async Task AddAsync(RobotOperation operation)
        {
            await _context.RobotOperations.AddAsync(operation);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RobotOperation operation)
        {
            _context.RobotOperations.Update(operation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var operation = await _context.RobotOperations.FindAsync(id);
            if (operation != null)
            {
                _context.RobotOperations.Remove(operation);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetTotalOperationsAsync()
        {
            return await _context.RobotOperations.CountAsync();
        }

        public async Task<int> GetSuccessfulOperationsAsync()
        {
            return await _context.RobotOperations.CountAsync(o => o.Success);
        }

        public async Task<double> GetAverageConfidenceAsync()
        {
            return await _context.RobotOperations
                .Where(o => o.Success)
                .AverageAsync(o => o.Confidence);
        }

        public async Task<Dictionary<string, int>> GetOperationsByClassificationAsync()
        {
            return await _context.RobotOperations
                .GroupBy(o => o.Classification)
                .Select(g => new { Classification = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Classification, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetOperationsByRobotAsync()
        {
            return await _context.RobotOperations
                .GroupBy(o => o.RobotId)
                .Select(g => new { RobotId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.RobotId, x => x.Count);
        }

        public async Task<TimeSpan> GetAverageProcessingTimeAsync()
        {
            var averageTicks = await _context.RobotOperations
                .Where(o => o.Success)
                .AverageAsync(o => (o.CompletedAt - o.StartedAt).Ticks);
            
            return TimeSpan.FromTicks((long)averageTicks);
        }
    }
}