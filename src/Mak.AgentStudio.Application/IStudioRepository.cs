using Mak.AgentStudio.Domain;

namespace Mak.AgentStudio.Application;

public interface IStudioRepository
{
    Task AddProjectAsync(Project project, CancellationToken cancellationToken = default);
    Task<Project?> GetProjectAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddExecutionAsync(AgentStudioExecution execution, CancellationToken cancellationToken = default);
    Task<AgentStudioExecution?> GetExecutionAsync(Guid id, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
