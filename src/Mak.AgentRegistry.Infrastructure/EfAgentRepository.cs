using System.Text.Json;
using Mak.AgentRegistry.Application;
using Mak.AgentRegistry.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Mak.AgentRegistry.Infrastructure;

public sealed class EfAgentRepository(AgentDbContext db) : IAgentRepository
{
    public Task<Agent?> GetAsync(Guid id, CancellationToken cancellationToken = default) => db.Agents.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Agent>> ListAsync(AgentStatus? status, CancellationToken cancellationToken = default) =>
        await db.Agents.Where(x => status == null || x.Status == status).OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public Task<bool> ExistsByNameAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default) =>
        db.Agents.AnyAsync(x => x.Name.ToLower() == name.Trim().ToLower() && (excludingId == null || x.Id != excludingId), cancellationToken);

    public Task AddAsync(Agent agent, CancellationToken cancellationToken = default) => db.Agents.AddAsync(agent, cancellationToken).AsTask();
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}

public static class InfrastructureRegistration
{
    public static IServiceCollection AddAgentRegistryInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AgentDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("AgentRegistry") ?? "Server=(localdb)\\mssqllocaldb;Database=MakAgentRegistry;Trusted_Connection=True;"));
        services.AddScoped<IAgentRepository, EfAgentRepository>();
        return services;
    }
}
