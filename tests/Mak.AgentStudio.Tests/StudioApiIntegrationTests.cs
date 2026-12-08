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
    public StudioApiIntegrationTests(StudioApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Project_execution_approval_and_run_complete_a_workflow()
    {
        var projectResponse = await _client.PostAsJsonAsync("/api/studio/projects", new { name = "Studio API", description = "integration" });
        using var projectJson = JsonDocument.Parse(await projectResponse.Content.ReadAsStringAsync());
        var projectId = projectJson.RootElement.GetProperty("id").GetGuid();
        var agentId = Guid.NewGuid();
        var createResponse = await _client.PostAsJsonAsync("/api/studio/executions", new { projectId, workflow = "feature", agentId, stages = new[] { "specification", "implementation" } });
        using var executionJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var executionId = executionJson.RootElement.GetProperty("id").GetGuid();

        var approveResponse = await _client.PostAsJsonAsync($"/api/studio/executions/{executionId}/approve", new { actor = "human-reviewer" });
        var runResponse = await _client.PostAsync($"/api/studio/executions/{executionId}/run", null);
        using var result = JsonDocument.Parse(await runResponse.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.Created, projectResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approveResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, runResponse.StatusCode);
        Assert.Equal((int)ExecutionStatus.Succeeded, result.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(2, result.RootElement.GetProperty("evidence").GetArrayLength());
    }
}

public sealed class StudioApiFactory : WebApplicationFactory<Program>, IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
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
