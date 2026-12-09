using Mak.AgentStudio.Domain;

namespace Mak.AgentStudio.Application;

public sealed record ProjectDto(Guid Id, string Name, string Description, DateTime CreatedAtUtc);
public sealed record ExecutionDto(Guid Id, Guid ProjectId, string Workflow, Guid AgentId, IReadOnlyList<string> Stages, ExecutionStatus Status, int Iteration, string? ApprovalActor, IReadOnlyCollection<ExecutionEvidence> Evidence, IReadOnlyCollection<ExecutionLog> Logs);

public static class StudioMappings
{
    public static ProjectDto ToDto(this Project project) => new(project.Id, project.Name, project.Description, project.CreatedAtUtc);
    public static ExecutionDto ToDto(this AgentStudioExecution execution) => new(execution.Id, execution.ProjectId, execution.Workflow, execution.AgentId, execution.Stages, execution.Status, execution.Iteration, execution.ApprovalActor, execution.Evidence, execution.Logs);
}
