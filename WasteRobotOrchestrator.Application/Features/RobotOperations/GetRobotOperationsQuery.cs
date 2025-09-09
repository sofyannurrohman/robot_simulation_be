using MediatR;
using WasteRobotOrchestrator.Application.Features.RobotOperations.Queries;
using WasteRobotOrchestrator.Domain.Entities;
using WasteRobotOrchestrator.Domain.Interfaces.Repositories;

namespace WasteRobotOrchestrator.Application.Features.RobotOperations.Queries
{
    public class GetRobotOperationsQuery : IRequest<List<RobotOperation>>
    {
        public string? RobotId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Classification { get; set; }
    }
}

public class GetRobotOperationsQueryHandler : IRequestHandler<GetRobotOperationsQuery, List<RobotOperation>>
{
    private readonly IRobotOperationRepository _repository;

    public GetRobotOperationsQueryHandler(IRobotOperationRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<RobotOperation>> Handle(GetRobotOperationsQuery request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(request.RobotId))
            return await _repository.GetByRobotIdAsync(request.RobotId);
        
        if (request.StartDate.HasValue && request.EndDate.HasValue)
            return await _repository.GetByDateRangeAsync(request.StartDate.Value, request.EndDate.Value);
        
        if (!string.IsNullOrEmpty(request.Classification))
            return await _repository.GetByClassificationAsync(request.Classification);
        
        return await _repository.GetAllAsync();
    }
}