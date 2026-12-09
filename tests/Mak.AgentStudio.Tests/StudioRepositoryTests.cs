using Mak.AgentStudio.Domain;
using Mak.AgentStudio.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Mak.AgentStudio.Tests;

public sealed class StudioRepositoryTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private StudioDbContext _db = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();
        _db = new StudioDbContext(new DbContextOptionsBuilder<StudioDbContext>().UseSqlite(_connection).Options);
        await _db.Database.EnsureCreatedAsync();
    }

    [Fact]
    public async Task Project_and_execution_survive_repository_reload()
    {
        var repository = new SqliteStudioRepository(_db);
        var project = Project.Create("Persisted project", "SQLite-backed");
        await repository.AddProjectAsync(project);
        await repository.SaveChangesAsync();
        var execution = AgentStudioExecution.Create(project.Id, "feature", Guid.NewGuid(), ["spec"]);
        await repository.AddExecutionAsync(execution);
        await repository.SaveChangesAsync();

        var reloaded = await new SqliteStudioRepository(_db).GetExecutionAsync(execution.Id);

        Assert.NotNull(reloaded);
        Assert.Equal(ExecutionStatus.PendingApproval, reloaded!.Status);
        Assert.Equal(project.Id, reloaded.ProjectId);
    }

    [Fact]
    public async Task Target_must_be_explicitly_approved()
    {
        var repository = new SqliteStudioRepository(_db);
        var agentId = Guid.NewGuid();

        Assert.False(await repository.IsExecutionTargetApprovedAsync(agentId, "feature"));
        await repository.ApproveExecutionTargetAsync(agentId, "feature", "human-reviewer");
        await repository.SaveChangesAsync();

        Assert.True(await repository.IsExecutionTargetApprovedAsync(agentId, "feature"));
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
