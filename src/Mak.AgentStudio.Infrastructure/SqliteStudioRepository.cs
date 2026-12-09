using System.Text.Json;
using Mak.AgentStudio.Application;
using Mak.AgentStudio.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Mak.AgentStudio.Infrastructure;

public sealed class SqliteStudioRepository(StudioDbContext db) : IStudioRepository
{
    private readonly Dictionary<Guid, AgentStudioExecution> _trackedExecutions = [];

    public async Task AddProjectAsync(Project project, CancellationToken cancellationToken = default) =>
        await db.Projects.AddAsync(new ProjectRecord { Id = project.Id, Name = project.Name, Description = project.Description, CreatedAtUtc = project.CreatedAtUtc }, cancellationToken);

    public async Task<Project?> GetProjectAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var record = await db.Projects.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        return record is null ? null : Project.Rehydrate(record.Id, record.Name, record.Description, record.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<Project>> ListProjectsAsync(CancellationToken cancellationToken = default) =>
        (await db.Projects.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken)).Select(x => Project.Rehydrate(x.Id, x.Name, x.Description, x.CreatedAtUtc)).ToArray();

    public async Task AddExecutionAsync(AgentStudioExecution execution, CancellationToken cancellationToken = default)
    {
        _trackedExecutions[execution.Id] = execution;
        await db.Executions.AddAsync(ToRecord(execution), cancellationToken);
    }

    public async Task<AgentStudioExecution?> GetExecutionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (_trackedExecutions.TryGetValue(id, out var tracked)) return tracked;
        var record = await db.Executions.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (record is null) return null;
        var execution = FromRecord(record);
        _trackedExecutions[id] = execution;
        return execution;
    }

    public async Task<IReadOnlyList<AgentStudioExecution>> ListExecutionsAsync(Guid? projectId = null, CancellationToken cancellationToken = default)
    {
        var records = await db.Executions.AsNoTracking().Where(x => projectId == null || x.ProjectId == projectId).OrderByDescending(x => x.Id).ToListAsync(cancellationToken);
        return records.Select(FromRecord).ToArray();
    }

    public Task<bool> IsExecutionTargetApprovedAsync(Guid agentId, string workflow, CancellationToken cancellationToken = default) =>
        db.ApprovedTargets.AnyAsync(x => x.AgentId == agentId && x.Workflow == workflow.Trim(), cancellationToken);

    public Task ApproveExecutionTargetAsync(Guid agentId, string workflow, string actor, CancellationToken cancellationToken = default) =>
        db.ApprovedTargets.AddAsync(new ApprovedTargetRecord { AgentId = agentId, Workflow = workflow.Trim(), ApprovedBy = actor, ApprovedAtUtc = DateTime.UtcNow }, cancellationToken).AsTask();

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await db.SaveChangesAsync(cancellationToken);
        foreach (var execution in _trackedExecutions.Values)
        {
            var record = await db.Executions.SingleAsync(x => x.Id == execution.Id, cancellationToken);
            CopyToRecord(execution, record);
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    private static ExecutionRecord ToRecord(AgentStudioExecution x) => new() { Id = x.Id, ProjectId = x.ProjectId, Workflow = x.Workflow, AgentId = x.AgentId, StagesJson = JsonSerializer.Serialize(x.Stages), Status = x.Status.ToString(), Iteration = x.Iteration, ApprovalActor = x.ApprovalActor, CompletedStagesJson = JsonSerializer.Serialize(x.CompletedStages), EvidenceJson = JsonSerializer.Serialize(x.Evidence), LogsJson = JsonSerializer.Serialize(x.Logs) };
    private static void CopyToRecord(AgentStudioExecution x, ExecutionRecord record)
    {
        record.Status = x.Status.ToString(); record.Iteration = x.Iteration; record.ApprovalActor = x.ApprovalActor;
        record.CompletedStagesJson = JsonSerializer.Serialize(x.CompletedStages); record.EvidenceJson = JsonSerializer.Serialize(x.Evidence); record.LogsJson = JsonSerializer.Serialize(x.Logs);
    }
    private static AgentStudioExecution FromRecord(ExecutionRecord x) => AgentStudioExecution.Rehydrate(x.Id, x.ProjectId, x.Workflow, x.AgentId, JsonSerializer.Deserialize<string[]>(x.StagesJson) ?? [], Enum.Parse<ExecutionStatus>(x.Status), x.Iteration, x.ApprovalActor, JsonSerializer.Deserialize<string[]>(x.CompletedStagesJson) ?? [], JsonSerializer.Deserialize<List<ExecutionEvidence>>(x.EvidenceJson) ?? [], JsonSerializer.Deserialize<List<ExecutionLog>>(x.LogsJson) ?? []);
}

public static class StudioInfrastructureRegistration
{
    public static IServiceCollection AddStudioInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<StudioDbContext>(options => options.UseSqlite(configuration.GetConnectionString("AgentStudio") ?? "Data Source=mak-agent-studio.db"));
        services.AddScoped<IStudioRepository, SqliteStudioRepository>();
        return services;
    }
}
