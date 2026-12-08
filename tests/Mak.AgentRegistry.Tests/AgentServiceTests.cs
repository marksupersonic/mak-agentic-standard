using Mak.AgentRegistry.Application;
using Mak.AgentRegistry.Domain;

namespace Mak.AgentRegistry.Tests;

public sealed class AgentServiceTests
{
    [Fact]
    public async Task Create_persists_agent_and_returns_draft()
    {
        var repository = new FakeAgentRepository();
        var service = new AgentService(repository);

        var result = await service.CreateAsync(Request("Developer"));

        Assert.Equal("Developer", result.Name);
        Assert.Equal(AgentStatus.Draft, result.Status);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task Create_rejects_duplicate_name_case_insensitively()
    {
        var repository = new FakeAgentRepository();
        var service = new AgentService(repository);
        await service.CreateAsync(Request("Developer"));

        await Assert.ThrowsAsync<DuplicateAgentNameException>(() => service.CreateAsync(Request("developer")));
    }

    [Fact]
    public async Task Get_missing_agent_throws_not_found()
    {
        var service = new AgentService(new FakeAgentRepository());

        await Assert.ThrowsAsync<AgentNotFoundException>(() => service.GetAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task List_filters_by_status_in_name_order()
    {
        var repository = new FakeAgentRepository();
        var service = new AgentService(repository);
        await service.CreateAsync(Request("Zed"));
        var active = await service.CreateAsync(Request("Alpha"));
        await service.ActivateAsync(active.Id);

        var result = await service.ListAsync(AgentStatus.Active);

        var item = Assert.Single(result);
        Assert.Equal("Alpha", item.Name);
    }

    [Fact]
    public async Task Update_preserves_id_and_changes_metadata()
    {
        var repository = new FakeAgentRepository();
        var service = new AgentService(repository);
        var created = await service.CreateAsync(Request("Developer"));

        var updated = await service.UpdateAsync(created.Id, new UpdateAgentRequest("Architect", "0.2.0", "Architect", "Design systems.", ["design"], ["docs/**"]));

        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("Architect", updated.Name);
        Assert.Equal("0.2.0", updated.Version);
    }

    [Fact]
    public async Task Activate_and_deactivate_follow_domain_transitions()
    {
        var repository = new FakeAgentRepository();
        var service = new AgentService(repository);
        var created = await service.CreateAsync(Request("QA"));

        var active = await service.ActivateAsync(created.Id);
        var inactive = await service.DeactivateAsync(created.Id);

        Assert.Equal(AgentStatus.Active, active.Status);
        Assert.Equal(AgentStatus.Inactive, inactive.Status);
    }

    private static CreateAgentRequest Request(string name) => new(name, "0.1.0", "role", "objective", ["capability"], ["permission"]);

    private sealed class FakeAgentRepository : IAgentRepository
    {
        public List<Agent> Items { get; } = [];
        public Task<Agent?> GetAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(Items.SingleOrDefault(x => x.Id == id));
        public Task<IReadOnlyList<Agent>> ListAsync(AgentStatus? status, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Agent>>(Items.Where(x => status is null || x.Status == status).OrderBy(x => x.Name).ToArray());
        public Task<bool> ExistsByNameAsync(string name, Guid? excludingId = null, CancellationToken cancellationToken = default) => Task.FromResult(Items.Any(x => x.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase) && x.Id != excludingId));
        public Task AddAsync(Agent agent, CancellationToken cancellationToken = default) { Items.Add(agent); return Task.CompletedTask; }
        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
