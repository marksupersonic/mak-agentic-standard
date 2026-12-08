using Mak.AgentStudio.Domain;

namespace Mak.AgentStudio.Tests;

public sealed class AgentStudioExecutionTests
{
    private static AgentStudioExecution CreateExecution() => AgentStudioExecution.Create(Guid.NewGuid(), "feature", Guid.NewGuid(), ["specification", "implementation"]);

    [Fact]
    public void Create_starts_pending_approval()
    {
        var execution = CreateExecution();

        Assert.Equal(ExecutionStatus.PendingApproval, execution.Status);
        Assert.Equal(0, execution.Iteration);
    }

    [Fact]
    public void Human_approval_starts_execution()
    {
        var execution = CreateExecution();

        execution.Approve("reviewer@example.test");

        Assert.Equal(ExecutionStatus.Running, execution.Status);
        Assert.Equal("reviewer@example.test", execution.ApprovalActor);
    }

    [Fact]
    public void Agent_cannot_approve_its_own_execution()
    {
        var agentId = Guid.NewGuid();
        var execution = AgentStudioExecution.Create(Guid.NewGuid(), "feature", agentId, ["specification"]);

        Assert.Throws<InvalidOperationException>(() => execution.Approve(agentId.ToString()));
    }

    [Fact]
    public void Stages_must_complete_sequentially_and_finish_execution()
    {
        var execution = CreateExecution();
        execution.Approve("human-reviewer");

        Assert.Throws<InvalidOperationException>(() => execution.CompleteStage("implementation", "late", "evidence://late"));
        execution.CompleteStage("specification", "approved", "evidence://specification");
        execution.CompleteStage("implementation", "implemented", "evidence://implementation");

        Assert.Equal(ExecutionStatus.Succeeded, execution.Status);
        Assert.Equal(2, execution.Evidence.Count);
        Assert.Equal(2, execution.Logs.Count);
    }

    [Fact]
    public void Quality_gate_blocks_and_allows_at_most_three_iterations()
    {
        var execution = CreateExecution();
        execution.Approve("human-reviewer");

        execution.FailQualityGate("tests failed");
        execution.Retry();
        execution.Approve("human-reviewer");
        execution.FailQualityGate("tests failed");
        execution.Retry();
        execution.Approve("human-reviewer");
        execution.FailQualityGate("tests failed");
        execution.Retry();

        Assert.Equal(ExecutionStatus.Failed, execution.Status);
        Assert.Equal(3, execution.Iteration);
    }
}
