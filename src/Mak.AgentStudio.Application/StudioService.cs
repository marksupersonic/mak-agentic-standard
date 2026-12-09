using Mak.AgentStudio.Domain;

namespace Mak.AgentStudio.Application;

public sealed class StudioService(IStudioRepository repository, IWorkflowExecutor? executor = null)
{
    public async Task<Project> CreateProjectAsync(string name, string description, CancellationToken cancellationToken = default)
    {
        var project = Project.Create(name, description);
        await repository.AddProjectAsync(project, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return project;
    }

    public async Task<AgentStudioExecution> CreateExecutionAsync(Guid projectId, string workflow, Guid agentId, IReadOnlyList<string> stages, CancellationToken cancellationToken = default)
    {
        if (await repository.GetProjectAsync(projectId, cancellationToken) is null) throw new ProjectNotFoundException(projectId);
        if (!await repository.IsExecutionTargetApprovedAsync(agentId, workflow, cancellationToken)) throw new ExecutionTargetNotApprovedException(agentId, workflow);
        var execution = AgentStudioExecution.Create(projectId, workflow, agentId, stages);
        await repository.AddExecutionAsync(execution, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return execution;
    }

    public async Task<AgentStudioExecution> ApproveExecutionAsync(Guid executionId, string actor, CancellationToken cancellationToken = default)
    {
        var execution = await GetExecutionAsync(executionId, cancellationToken);
        execution.Approve(actor);
        await repository.SaveChangesAsync(cancellationToken);
        return execution;
    }

    public async Task<AgentStudioExecution> GetExecutionAsync(Guid executionId, CancellationToken cancellationToken = default) =>
        await repository.GetExecutionAsync(executionId, cancellationToken) ?? throw new ExecutionNotFoundException(executionId);

    public async Task<AgentStudioExecution> RunExecutionAsync(Guid executionId, CancellationToken cancellationToken = default)
    {
        var execution = await GetExecutionAsync(executionId, cancellationToken);
        if (execution.Status != ExecutionStatus.Running) throw new InvalidOperationException("Only approved running executions can be executed.");
        await (executor ?? new DeterministicWorkflowExecutor()).ExecuteAsync(execution, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return execution;
    }

    public async Task<IReadOnlyList<ProjectDto>> ListProjectsAsync(CancellationToken cancellationToken = default) =>
        (await repository.ListProjectsAsync(cancellationToken)).Select(x => x.ToDto()).ToArray();

    public async Task<IReadOnlyList<ExecutionDto>> ListExecutionsAsync(Guid? projectId = null, CancellationToken cancellationToken = default) =>
        (await repository.ListExecutionsAsync(projectId, cancellationToken)).Select(x => x.ToDto()).ToArray();

    public async Task ApproveExecutionTargetAsync(Guid agentId, string workflow, string actor, CancellationToken cancellationToken = default)
    {
        if (agentId == Guid.Empty) throw new ArgumentException("Agent is required.", nameof(agentId));
        if (string.IsNullOrWhiteSpace(workflow)) throw new ArgumentException("Workflow is required.", nameof(workflow));
        await repository.ApproveExecutionTargetAsync(agentId, workflow, actor, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<AgentStudioExecution> FailQualityGateAsync(Guid executionId, string reason, CancellationToken cancellationToken = default)
    {
        var execution = await GetExecutionAsync(executionId, cancellationToken);
        execution.FailQualityGate(reason);
        await repository.SaveChangesAsync(cancellationToken);
        return execution;
    }

    public async Task<AgentStudioExecution> RetryExecutionAsync(Guid executionId, CancellationToken cancellationToken = default)
    {
        var execution = await GetExecutionAsync(executionId, cancellationToken);
        execution.Retry();
        await repository.SaveChangesAsync(cancellationToken);
        return execution;
    }
}

public sealed class ProjectNotFoundException(Guid id) : Exception($"Project '{id}' was not found.");
public sealed class ExecutionNotFoundException(Guid id) : Exception($"Execution '{id}' was not found.");
public sealed class ExecutionTargetNotApprovedException(Guid agentId, string workflow) : Exception($"Agent '{agentId}' is not approved for workflow '{workflow}'.");
