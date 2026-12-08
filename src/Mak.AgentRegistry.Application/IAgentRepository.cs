using Mak.AgentRegistry.Domain;

namespace Mak.AgentRegistry.Application;

public interface IAgentRepository
{
    Task<Agent?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Agent>> ListAsync(AgentStatus? status, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Agent agent, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
