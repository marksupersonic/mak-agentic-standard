using Mak.AgentRegistry.Domain;

namespace Mak.AgentRegistry.Application;

public sealed record CreateAgentRequest(string Name, string Version, string Role, string Objective,
    IReadOnlyCollection<string> Capabilities, IReadOnlyCollection<string> Permissions);

public sealed record UpdateAgentRequest(string Name, string Version, string Role, string Objective,
    IReadOnlyCollection<string> Capabilities, IReadOnlyCollection<string> Permissions);

public sealed record AgentDto(Guid Id, string Name, string Version, string Role, string Objective,
    IReadOnlyCollection<string> Capabilities, IReadOnlyCollection<string> Permissions, AgentStatus Status);

public sealed record AgentQuery(AgentStatus? Status);

public static class AgentMappings
{
    public static AgentDto ToDto(this Agent agent) => new(agent.Id, agent.Name, agent.Version, agent.Role,
        agent.Objective, agent.Capabilities.ToArray(), agent.Permissions.ToArray(), agent.Status);
}
