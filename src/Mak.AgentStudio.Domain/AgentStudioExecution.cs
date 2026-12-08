namespace Mak.AgentStudio.Domain;

public sealed class AgentStudioExecution
{
    private readonly List<ExecutionEvidence> _evidence = [];
    private readonly List<ExecutionLog> _logs = [];
    private readonly List<string> _completedStages = [];

    private AgentStudioExecution(Guid id, Guid projectId, string workflow, Guid agentId, IReadOnlyList<string> stages)
    {
        Id = id;
        ProjectId = projectId;
        Workflow = workflow;
        AgentId = agentId;
        Stages = stages;
        Status = ExecutionStatus.PendingApproval;
    }

    public Guid Id { get; }
    public Guid ProjectId { get; }
    public string Workflow { get; }
    public Guid AgentId { get; }
    public IReadOnlyList<string> Stages { get; }
    public ExecutionStatus Status { get; private set; }
    public int Iteration { get; private set; }
    public string? ApprovalActor { get; private set; }
    public IReadOnlyCollection<string> CompletedStages => _completedStages.AsReadOnly();
    public IReadOnlyCollection<ExecutionEvidence> Evidence => _evidence.AsReadOnly();
    public IReadOnlyCollection<ExecutionLog> Logs => _logs.AsReadOnly();

    public static AgentStudioExecution Create(Guid projectId, string workflow, Guid agentId, IReadOnlyList<string> stages)
    {
        if (projectId == Guid.Empty) throw new ArgumentException("Project is required.", nameof(projectId));
        if (string.IsNullOrWhiteSpace(workflow)) throw new ArgumentException("Workflow is required.", nameof(workflow));
        if (agentId == Guid.Empty) throw new ArgumentException("Agent is required.", nameof(agentId));
        if (stages is null || stages.Count == 0 || stages.Any(string.IsNullOrWhiteSpace)) throw new ArgumentException("At least one valid stage is required.", nameof(stages));
        return new AgentStudioExecution(Guid.NewGuid(), projectId, workflow.Trim(), agentId, stages);
    }

    public static AgentStudioExecution Rehydrate(Guid id, Guid projectId, string workflow, Guid agentId,
        IReadOnlyList<string> stages, ExecutionStatus status, int iteration, string? approvalActor,
        IEnumerable<string> completedStages, IEnumerable<ExecutionEvidence> evidence, IEnumerable<ExecutionLog> logs)
    {
        var execution = new AgentStudioExecution(id, projectId, workflow, agentId, stages)
        {
            Status = status,
            Iteration = iteration,
            ApprovalActor = approvalActor
        };
        execution._completedStages.AddRange(completedStages);
        execution._evidence.AddRange(evidence);
        execution._logs.AddRange(logs);
        return execution;
    }

    public void Approve(string actor)
    {
        if (string.IsNullOrWhiteSpace(actor)) throw new ArgumentException("Approval actor is required.", nameof(actor));
        if (actor.Equals(AgentId.ToString(), StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("An agent cannot approve its own execution.");
        if (Status != ExecutionStatus.PendingApproval) throw new InvalidOperationException("Only pending executions can be approved.");
        ApprovalActor = actor.Trim();
        Status = ExecutionStatus.Running;
    }

    public void CompleteStage(string stage, string summary, string evidenceUri)
    {
        if (Status != ExecutionStatus.Running) throw new InvalidOperationException("Only running executions can complete stages.");
        if (_completedStages.Contains(stage, StringComparer.OrdinalIgnoreCase)) throw new InvalidOperationException("Stage is already complete.");
        var expected = Stages[_completedStages.Count];
        if (!expected.Equals(stage, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException($"Stage '{stage}' is not the next sequential stage.");
        _completedStages.Add(stage);
        _logs.Add(new ExecutionLog(Guid.NewGuid(), Id, stage, summary, DateTime.UtcNow));
        _evidence.Add(new ExecutionEvidence(Guid.NewGuid(), Id, stage, "stage-summary", summary, evidenceUri, DateTime.UtcNow));
        if (_completedStages.Count == Stages.Count) Status = ExecutionStatus.Succeeded;
    }

    public void FailQualityGate(string reason)
    {
        if (Status != ExecutionStatus.Running) throw new InvalidOperationException("Only running executions can fail a quality gate.");
        Iteration++;
        _logs.Add(new ExecutionLog(Guid.NewGuid(), Id, "quality-gate", reason, DateTime.UtcNow));
        Status = ExecutionStatus.Blocked;
    }

    public void Retry()
    {
        if (Status != ExecutionStatus.Blocked) throw new InvalidOperationException("Only blocked executions can be retried.");
        Status = Iteration >= 3 ? ExecutionStatus.Failed : ExecutionStatus.PendingApproval;
    }
}
