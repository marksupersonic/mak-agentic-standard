namespace Mak.AgentRegistry.Domain;

public sealed class Agent
{
    private readonly List<string> _capabilities;
    private readonly List<string> _permissions;

    private Agent()
    {
        Name = string.Empty;
        Version = string.Empty;
        Role = string.Empty;
        Objective = string.Empty;
        _capabilities = [];
        _permissions = [];
    }

    private Agent(Guid id, string name, string version, string role, string objective,
        IEnumerable<string> capabilities, IEnumerable<string> permissions)
    {
        Id = id;
        Name = name;
        Version = version;
        Role = role;
        Objective = objective;
        _capabilities = NormalizeList(capabilities, nameof(capabilities));
        _permissions = NormalizeList(permissions, nameof(permissions));
        Status = AgentStatus.Draft;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Version { get; private set; }
    public string Role { get; private set; }
    public string Objective { get; private set; }
    public AgentStatus Status { get; private set; }
    public IReadOnlyCollection<string> Capabilities => _capabilities.AsReadOnly();
    public IReadOnlyCollection<string> Permissions => _permissions.AsReadOnly();

    public static Agent Create(string name, string version, string role, string objective,
        IEnumerable<string> capabilities, IEnumerable<string> permissions)
    {
        ValidateRequired(name, nameof(name), 100);
        ValidateRequired(version, nameof(version), 30);
        ValidateRequired(role, nameof(role), 100);
        ValidateRequired(objective, nameof(objective), 1000);
        return new Agent(Guid.NewGuid(), name.Trim(), version.Trim(), role.Trim(), objective.Trim(), capabilities, permissions);
    }

    public void Update(string name, string version, string role, string objective,
        IEnumerable<string> capabilities, IEnumerable<string> permissions)
    {
        ValidateRequired(name, nameof(name), 100);
        ValidateRequired(version, nameof(version), 30);
        ValidateRequired(role, nameof(role), 100);
        ValidateRequired(objective, nameof(objective), 1000);
        Name = name.Trim();
        Version = version.Trim();
        Role = role.Trim();
        Objective = objective.Trim();
        _capabilities.Clear();
        _capabilities.AddRange(NormalizeList(capabilities, nameof(capabilities)));
        _permissions.Clear();
        _permissions.AddRange(NormalizeList(permissions, nameof(permissions)));
    }

    public void Activate()
    {
        if (Status != AgentStatus.Draft)
            throw new InvalidOperationException("Only draft agents can be activated.");
        Status = AgentStatus.Active;
    }

    public void Deactivate()
    {
        if (Status != AgentStatus.Active)
            throw new InvalidOperationException("Only active agents can be deactivated.");
        Status = AgentStatus.Inactive;
    }

    private static void ValidateRequired(string value, string name, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("A value is required.", name);
        if (value.Trim().Length > maxLength) throw new ArgumentException($"Value cannot exceed {maxLength} characters.", name);
    }

    private static List<string> NormalizeList(IEnumerable<string> values, string name)
    {
        ArgumentNullException.ThrowIfNull(values, name);
        var result = values.Select(value => value?.Trim() ?? string.Empty).ToList();
        if (result.Any(string.IsNullOrWhiteSpace)) throw new ArgumentException("Values cannot be empty.", name);
        if (result.Distinct(StringComparer.OrdinalIgnoreCase).Count() != result.Count)
            throw new ArgumentException("Values cannot contain duplicates.", name);
        return result;
    }
}
