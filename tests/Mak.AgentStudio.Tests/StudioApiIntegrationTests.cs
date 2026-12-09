using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Mak.AgentStudio.Domain;
using Mak.AgentStudio.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Mak.AgentStudio.Tests;

public sealed class StudioApiIntegrationTests : IClassFixture<StudioApiFactory>
{
    private readonly HttpClient _client;
    private readonly StudioApiFactory _factory;
    public StudioApiIntegrationTests(StudioApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-MAK-API-KEY", "test-key");
        _client.DefaultRequestHeaders.Add("X-MAK-ACTOR", "human-reviewer");
    }

    [Fact]
    public async Task Missing_api_key_is_rejected()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/studio/projects");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Project_execution_approval_and_run_complete_a_workflow()
    {
        var projectResponse = await _client.PostAsJsonAsync("/api/studio/projects", new { name = "Studio API", description = "integration" });
        using var projectJson = JsonDocument.Parse(await projectResponse.Content.ReadAsStringAsync());
        var projectId = projectJson.RootElement.GetProperty("id").GetGuid();
        var agentId = Guid.NewGuid();
        var approvalTarget = await _client.PostAsJsonAsync("/api/studio/approved-targets", new { projectId, workflow = "feature", agentId, stages = Array.Empty<string>() });
        var createResponse = await _client.PostAsJsonAsync("/api/studio/executions", new { projectId, workflow = "feature", agentId, stages = new[] { "specification", "implementation" } });
        using var executionJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var executionId = executionJson.RootElement.GetProperty("id").GetGuid();

        var approveResponse = await _client.PostAsJsonAsync($"/api/studio/executions/{executionId}/approve", new { actor = "human-reviewer" });
        var runResponse = await _client.PostAsync($"/api/studio/executions/{executionId}/run", null);
        using var result = JsonDocument.Parse(await runResponse.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.Created, projectResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, approvalTarget.StatusCode);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approveResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, runResponse.StatusCode);
        Assert.Equal((int)ExecutionStatus.Succeeded, result.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(2, result.RootElement.GetProperty("evidence").GetArrayLength());
    }

    [Fact]
    public async Task Unapproved_target_is_rejected()
    {
        var projectResponse = await _client.PostAsJsonAsync("/api/studio/projects", new { name = "Unapproved project", description = "security" });
        using var projectJson = JsonDocument.Parse(await projectResponse.Content.ReadAsStringAsync());
        var projectId = projectJson.RootElement.GetProperty("id").GetGuid();

        var response = await _client.PostAsJsonAsync("/api/studio/executions", new { projectId, workflow = "feature", agentId = Guid.NewGuid(), stages = new[] { "specification" } });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Quality_gate_can_block_then_retry_after_human_approval()
    {
        var projectResponse = await _client.PostAsJsonAsync("/api/studio/projects", new { name = "Gate project", description = "quality" });
        using var projectJson = JsonDocument.Parse(await projectResponse.Content.ReadAsStringAsync());
        var projectId = projectJson.RootElement.GetProperty("id").GetGuid();
        var agentId = Guid.NewGuid();
        await _client.PostAsJsonAsync("/api/studio/approved-targets", new { projectId, workflow = "feature", agentId, stages = Array.Empty<string>() });
        var create = await _client.PostAsJsonAsync("/api/studio/executions", new { projectId, workflow = "feature", agentId, stages = new[] { "specification" } });
        using var executionJson = JsonDocument.Parse(await create.Content.ReadAsStringAsync());
        var executionId = executionJson.RootElement.GetProperty("id").GetGuid();
        await _client.PostAsJsonAsync($"/api/studio/executions/{executionId}/approve", new { actor = "ignored" });

        var blocked = await _client.PostAsJsonAsync($"/api/studio/executions/{executionId}/fail-gate", "tests failed");
        var retry = await _client.PostAsync($"/api/studio/executions/{executionId}/retry", null);

        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
    }
}

public sealed class StudioApiFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("MAK_API_KEY", "test-key");
        builder.UseSetting("MAK_API_ACTOR_TYPE", "human");
        _connection.Open();
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<StudioDbContext>));
            if (descriptor is not null) services.Remove(descriptor);
            services.AddDbContext<StudioDbContext>(options => options.UseSqlite(_connection));
            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            scope.ServiceProvider.GetRequiredService<StudioDbContext>().Database.EnsureCreated();
        });
    }

    public new void Dispose()
    {
        _connection.Dispose();
        base.Dispose();
    }
}
