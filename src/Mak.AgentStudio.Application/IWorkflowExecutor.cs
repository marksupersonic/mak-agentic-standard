using Mak.AgentStudio.Domain;

namespace Mak.AgentStudio.Application;

public interface IWorkflowExecutor
{
    Task ExecuteAsync(AgentStudioExecution execution, CancellationToken cancellationToken = default);
}

public sealed class DeterministicWorkflowExecutor : IWorkflowExecutor
{
    public Task ExecuteAsync(AgentStudioExecution execution, CancellationToken cancellationToken = default)
    {
        foreach (var stage in execution.Stages)
        {
            cancellationToken.ThrowIfCancellationRequested();
            execution.CompleteStage(stage, $"Stage '{stage}' completed by deterministic executor.", $"evidence://execution/{execution.Id}/{stage}");
        }
        return Task.CompletedTask;
    }
}
