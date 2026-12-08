using System.Net;
using System.Net.Http.Json;
using Mak.AgentRegistry.Application;
using Mak.AgentRegistry.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Mak.AgentRegistry.Tests;

public sealed class AgentApiIntegrationTests : IClassFixture<AgentApiFactory>
{
    private readonly HttpClient _client;

    public AgentApiIntegrationTests(AgentApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Create_then_get_agent_uses_sqlite_persistence()
    {
        var request = new CreateAgentRequest("API Agent", "0.1.0", "QA", "Verify APIs.", ["http"], ["api/**"]);

        var createResponse = await _client.PostAsJsonAsync("/api/agents", request);
        var created = await createResponse.Content.ReadFromJsonAsync<AgentDto>();
        var getResponse = await _client.GetAsync($"/api/agents/{created!.Id}");

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var loaded = await getResponse.Content.ReadFromJsonAsync<AgentDto>();
        Assert.Equal(created.Id, loaded!.Id);
        Assert.Equal("API Agent", loaded.Name);
        Assert.Equal(Mak.AgentRegistry.Domain.AgentStatus.Draft, loaded.Status);
    }

    [Fact]
    public async Task Duplicate_name_returns_conflict()
    {
        var request = new CreateAgentRequest("Unique API Agent", "0.1.0", "QA", "Verify APIs.", ["http"], ["api/**"]);

        await _client.PostAsJsonAsync("/api/agents", request);
        var duplicateResponse = await _client.PostAsJsonAsync("/api/agents", request);

        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task Activate_then_deactivate_changes_status_and_rejects_invalid_repeat()
    {
        var create = await _client.PostAsJsonAsync("/api/agents", new CreateAgentRequest("Lifecycle API Agent", "0.1.0", "QA", "Verify lifecycle.", ["http"], ["api/**"]));
        var agent = await create.Content.ReadFromJsonAsync<AgentDto>();

        var activate = await _client.PostAsync($"/api/agents/{agent!.Id}/activate", null);
        var deactivate = await _client.PostAsync($"/api/agents/{agent.Id}/deactivate", null);
        var repeat = await _client.PostAsync($"/api/agents/{agent.Id}/deactivate", null);

        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deactivate.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, repeat.StatusCode);
    }

    [Fact]
    public async Task Invalid_create_returns_bad_request()
    {
        var response = await _client.PostAsJsonAsync("/api/agents", new CreateAgentRequest("", "", "", "", [], []));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_then_list_by_status_returns_updated_agent()
    {
        var create = await _client.PostAsJsonAsync("/api/agents", new CreateAgentRequest("Update API Agent", "0.1.0", "Developer", "Initial objective.", ["coding"], ["src/**"]));
        var agent = await create.Content.ReadFromJsonAsync<AgentDto>();
        var update = await _client.PutAsJsonAsync($"/api/agents/{agent!.Id}", new UpdateAgentRequest("Updated API Agent", "0.2.0", "Architect", "Updated objective.", ["design"], ["docs/**"]));
        var list = await _client.GetFromJsonAsync<IReadOnlyList<AgentDto>>("/api/agents?status=Draft");

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var updated = await update.Content.ReadFromJsonAsync<AgentDto>();
        Assert.Equal(agent.Id, updated!.Id);
        Assert.Equal("Updated API Agent", updated.Name);
        Assert.Contains(list!, item => item.Id == agent.Id && item.Version == "0.2.0");
    }
}

public sealed class AgentApiFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AgentDbContext>));
            if (descriptor is not null) services.Remove(descriptor);
            services.AddDbContext<AgentDbContext>(options => options.UseSqlite(_connection));
            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            scope.ServiceProvider.GetRequiredService<AgentDbContext>().Database.Migrate();
        });
    }

    public new void Dispose()
    {
        _connection.Dispose();
        base.Dispose();
    }
}
