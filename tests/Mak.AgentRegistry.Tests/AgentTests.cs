using Mak.AgentRegistry.Domain;

namespace Mak.AgentRegistry.Tests;

public sealed class AgentTests
{
    private static Agent CreateAgent() => Agent.Create("Developer", "0.1.0", "Developer", "Implement approved work.", ["coding"], ["src/**"]);

    [Fact]
    public void Create_starts_in_draft_with_normalized_values()
    {
        var agent = Agent.Create(" Developer ", " 0.1.0 ", " Developer ", " Implement work. ", ["coding"], ["src/**"]);

        Assert.Equal(AgentStatus.Draft, agent.Status);
        Assert.Equal("Developer", agent.Name);
        Assert.Equal("0.1.0", agent.Version);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_rejects_missing_required_name(string name)
    {
        Assert.Throws<ArgumentException>(() => Agent.Create(name, "0.1.0", "role", "objective", ["capability"], ["permission"]));
    }

    [Fact]
    public void Create_rejects_duplicate_capabilities()
    {
        Assert.Throws<ArgumentException>(() => Agent.Create("name", "0.1.0", "role", "objective", ["read", "READ"], ["src/**"]));
    }

    [Fact]
    public void Activate_changes_draft_to_active()
    {
        var agent = CreateAgent();

        agent.Activate();

        Assert.Equal(AgentStatus.Active, agent.Status);
    }

    [Fact]
    public void Deactivate_changes_active_to_inactive()
    {
        var agent = CreateAgent();
        agent.Activate();

        agent.Deactivate();

        Assert.Equal(AgentStatus.Inactive, agent.Status);
    }

    [Fact]
    public void Deactivate_rejects_draft_agent()
    {
        Assert.Throws<InvalidOperationException>(() => CreateAgent().Deactivate());
    }

    [Fact]
    public void Activate_rejects_inactive_agent()
    {
        var agent = CreateAgent();
        agent.Activate();
        agent.Deactivate();

        Assert.Throws<InvalidOperationException>(() => agent.Activate());
    }
}
