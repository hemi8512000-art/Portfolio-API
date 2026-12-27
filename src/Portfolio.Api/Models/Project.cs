namespace Portfolio.Api.Models;

/// <summary>
/// A single portfolio project entry.
/// </summary>
public record Project
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string[] Tech { get; init; } = Array.Empty<string>();
    public string? DemoUrl { get; init; }
    public string? RepoUrl { get; init; }
}
