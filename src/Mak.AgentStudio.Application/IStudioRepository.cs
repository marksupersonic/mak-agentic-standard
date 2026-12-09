using Mak.AgentStudio.Domain;

namespace Mak.AgentStudio.Application;

public interface IStudioRepository
{
    Task AddProjectAsync(Project project, CancellationToken cancellationToken = default);
    Task<Project?> GetProjectAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Project>> ListProjectsAsync(CancellationToken cancellationToken = default);
    Task AddExecutionAsync(AgentStudioExecution execution, CancellationToken cancellationToken = default);
    Task<AgentStudioExecution?> GetExecutionAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AgentStudioExecution>> ListExecutionsAsync(Guid? projectId = null, CancellationToken cancellationToken = default);
    Task<bool> IsExecutionTargetApprovedAsync(Guid agentId, string workflow, CancellationToken cancellationToken = default);
    Task ApproveExecutionTargetAsync(Guid agentId, string workflow, string actor, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
