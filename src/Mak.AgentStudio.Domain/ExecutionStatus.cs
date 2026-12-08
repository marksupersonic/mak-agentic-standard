namespace Mak.AgentStudio.Domain;

public enum ExecutionStatus
{
    Draft,
    PendingApproval,
    Running,
    Blocked,
    Succeeded,
    Failed
}
