namespace Mak.AgentStudio.Domain;

public sealed class Project
{
    private Project(Guid id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    public Guid Id { get; }
    public string Name { get; }
    public string Description { get; }
    public DateTime CreatedAtUtc { get; } = DateTime.UtcNow;

    public static Project Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Project name is required.", nameof(name));
        if (name.Trim().Length > 100) throw new ArgumentException("Project name cannot exceed 100 characters.", nameof(name));
        return new Project(Guid.NewGuid(), name.Trim(), description?.Trim() ?? string.Empty);
    }
}
