using Mak.AgentRegistry.Domain;

namespace Mak.AgentRegistry.Application;

public sealed class AgentService(IAgentRepository repository)
{
    public async Task<AgentDto> CreateAsync(CreateAgentRequest request, CancellationToken cancellationToken = default)
    {
        if (await repository.ExistsByNameAsync(request.Name, cancellationToken: cancellationToken))
            throw new DuplicateAgentNameException(request.Name);
        var agent = Agent.Create(request.Name, request.Version, request.Role, request.Objective,
            request.Capabilities, request.Permissions);
        await repository.AddAsync(agent, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return agent.ToDto();
    }

    public async Task<IReadOnlyList<AgentDto>> ListAsync(AgentStatus? status, CancellationToken cancellationToken = default) =>
        (await repository.ListAsync(status, cancellationToken)).Select(x => x.ToDto()).ToArray();

    public async Task<AgentDto> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        (await repository.GetAsync(id, cancellationToken) ?? throw new AgentNotFoundException(id)).ToDto();

    public async Task<AgentDto> UpdateAsync(Guid id, UpdateAgentRequest request, CancellationToken cancellationToken = default)
    {
        var agent = await repository.GetAsync(id, cancellationToken) ?? throw new AgentNotFoundException(id);
        if (await repository.ExistsByNameAsync(request.Name, id, cancellationToken))
            throw new DuplicateAgentNameException(request.Name);
        agent.Update(request.Name, request.Version, request.Role, request.Objective, request.Capabilities, request.Permissions);
        await repository.SaveChangesAsync(cancellationToken);
        return agent.ToDto();
    }

    public Task<AgentDto> ActivateAsync(Guid id, CancellationToken cancellationToken = default) => ChangeStateAsync(id, x => x.Activate(), cancellationToken);
    public Task<AgentDto> DeactivateAsync(Guid id, CancellationToken cancellationToken = default) => ChangeStateAsync(id, x => x.Deactivate(), cancellationToken);

    private async Task<AgentDto> ChangeStateAsync(Guid id, Action<Agent> transition, CancellationToken cancellationToken)
    {
        var agent = await repository.GetAsync(id, cancellationToken) ?? throw new AgentNotFoundException(id);
        transition(agent);
        await repository.SaveChangesAsync(cancellationToken);
        return agent.ToDto();
    }
}

public sealed class AgentNotFoundException(Guid id) : Exception($"Agent '{id}' was not found.");
public sealed class DuplicateAgentNameException(string name) : Exception($"Agent name '{name}' already exists.");
