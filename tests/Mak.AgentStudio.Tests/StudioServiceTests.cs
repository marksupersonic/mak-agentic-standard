using Mak.AgentStudio.Application;
using Mak.AgentStudio.Domain;

namespace Mak.AgentStudio.Tests;

public sealed class StudioServiceTests
{
    [Fact]
    public async Task Create_execution_requires_existing_project()
    {
        var service = new StudioService(new FakeRepository());

        await Assert.ThrowsAsync<ProjectNotFoundException>(() => service.CreateExecutionAsync(Guid.NewGuid(), "feature", Guid.NewGuid(), ["specification"]));
    }

    [Fact]
    public async Task Create_project_then_execution_is_pending_approval()
    {
        var repository = new FakeRepository();
        var service = new StudioService(repository);
        var project = await service.CreateProjectAsync("Pilot", "Agent Studio pilot");

        var execution = await service.CreateExecutionAsync(project.Id, "feature", Guid.NewGuid(), ["specification"]);

        Assert.Equal(project.Id, execution.ProjectId);
        Assert.Equal(ExecutionStatus.PendingApproval, execution.Status);
    }

    private sealed class FakeRepository : IStudioRepository
    {
        private readonly List<Project> _projects = [];
        private readonly List<AgentStudioExecution> _executions = [];
        public Task AddProjectAsync(Project project, CancellationToken cancellationToken = default) { _projects.Add(project); return Task.CompletedTask; }
        public Task<Project?> GetProjectAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(_projects.SingleOrDefault(x => x.Id == id));
        public Task<IReadOnlyList<Project>> ListProjectsAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Project>>(_projects);
        public Task AddExecutionAsync(AgentStudioExecution execution, CancellationToken cancellationToken = default) { _executions.Add(execution); return Task.CompletedTask; }
        public Task<AgentStudioExecution?> GetExecutionAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(_executions.SingleOrDefault(x => x.Id == id));
        public Task<IReadOnlyList<AgentStudioExecution>> ListExecutionsAsync(Guid? projectId = null, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<AgentStudioExecution>>(_executions.Where(x => projectId == null || x.ProjectId == projectId).ToArray());
        public Task<bool> IsExecutionTargetApprovedAsync(Guid agentId, string workflow, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task ApproveExecutionTargetAsync(Guid agentId, string workflow, string actor, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
