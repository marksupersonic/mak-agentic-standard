using Microsoft.EntityFrameworkCore;

namespace Mak.AgentStudio.Infrastructure;

public sealed class StudioDbContext(DbContextOptions<StudioDbContext> options) : DbContext(options)
{
    public DbSet<ProjectRecord> Projects => Set<ProjectRecord>();
    public DbSet<ExecutionRecord> Executions => Set<ExecutionRecord>();
    public DbSet<ApprovedTargetRecord> ApprovedTargets => Set<ApprovedTargetRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProjectRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<ExecutionRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<ApprovedTargetRecord>().HasKey(x => new { x.AgentId, x.Workflow });
        modelBuilder.Entity<ProjectRecord>().Property(x => x.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<ExecutionRecord>().Property(x => x.Workflow).HasMaxLength(100).IsRequired();
    }
}

public sealed class ApprovedTargetRecord
{
    public Guid AgentId { get; set; }
    public string Workflow { get; set; } = string.Empty;
    public string ApprovedBy { get; set; } = string.Empty;
    public DateTime ApprovedAtUtc { get; set; }
}

public sealed class ProjectRecord
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class ExecutionRecord
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Workflow { get; set; } = string.Empty;
    public Guid AgentId { get; set; }
    public string StagesJson { get; set; } = "[]";
    public string Status { get; set; } = "PendingApproval";
    public int Iteration { get; set; }
    public string? ApprovalActor { get; set; }
    public string CompletedStagesJson { get; set; } = "[]";
    public string EvidenceJson { get; set; } = "[]";
    public string LogsJson { get; set; } = "[]";
}
