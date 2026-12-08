namespace Mak.AgentStudio.Domain;

public sealed record ExecutionEvidence(Guid Id, Guid ExecutionId, string Stage, string Type, string Summary, string Uri, DateTime CreatedAtUtc);
public sealed record ExecutionLog(Guid Id, Guid ExecutionId, string Stage, string Summary, DateTime CreatedAtUtc);
