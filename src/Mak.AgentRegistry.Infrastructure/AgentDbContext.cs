using Mak.AgentRegistry.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;

namespace Mak.AgentRegistry.Infrastructure;

public sealed class AgentDbContext(DbContextOptions<AgentDbContext> options) : DbContext(options)
{
    public DbSet<Agent> Agents => Set<Agent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var listComparer = new ValueComparer<List<string>>(
            (left, right) => left == null && right == null || left != null && right != null && left.SequenceEqual(right),
            value => value.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode(StringComparison.OrdinalIgnoreCase))),
            value => value.ToList());
        var entity = modelBuilder.Entity<Agent>();
        entity.HasKey(x => x.Id);
        entity.HasIndex(x => x.Name).IsUnique();
        entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
        entity.Property(x => x.Version).HasMaxLength(30).IsRequired();
        entity.Property(x => x.Role).HasMaxLength(100).IsRequired();
        entity.Property(x => x.Objective).HasMaxLength(1000).IsRequired();
        entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        entity.Property<List<string>>("_capabilities").HasColumnName("Capabilities")
            .HasConversion(value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                value => JsonSerializer.Deserialize<List<string>>(value, (JsonSerializerOptions?)null) ?? new List<string>())
            .IsRequired()
            .Metadata.SetValueComparer(listComparer);
        entity.Property<List<string>>("_permissions").HasColumnName("Permissions")
            .HasConversion(value => JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
                value => JsonSerializer.Deserialize<List<string>>(value, (JsonSerializerOptions?)null) ?? new List<string>())
            .IsRequired()
            .Metadata.SetValueComparer(listComparer);
    }
}
