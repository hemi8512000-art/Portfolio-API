using Portfolio.Api.Models;

namespace Portfolio.Api.Services;

/// <summary>
/// Thread‑safe in‑memory project store.
/// Swap this for EF Core + SQLite when you want persistence.
/// </summary>
public class ProjectStore
{
    private readonly object _lock = new();
    private readonly List<Project> _projects = [];
    private int _nextId = 1;

    public ProjectStore()
    {
        // Seed one sample so the API returns something on first run.
        Add(new Project
        {
            Name = "Portfolio-API",
            Description = "The very API you are looking at — a minimal ASP.NET Core 8 portfolio backend.",
            Tech = [".NET 8", "Minimal API", "Swagger", "Docker"],
            RepoUrl = "https://github.com/hemi8512000-art/Portfolio-API"
        });
    }

    public IReadOnlyList<Project> Search(string? tag)
    {
        lock (_lock)
        {
            if (string.IsNullOrWhiteSpace(tag))
                return _projects.ToList();

            return _projects
                .Where(p => (p.Tech ?? []).Any(t =>
                    t.Contains(tag, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }
    }

    public Project? Get(int id)
    {
        lock (_lock) return _projects.FirstOrDefault(p => p.Id == id);
    }

    public Project Add(Project project)
    {
        lock (_lock)
        {
            var created = project with { Id = _nextId++ };
            _projects.Add(created);
            return created;
        }
    }

    public Project? Update(int id, Project project)
    {
        lock (_lock)
        {
            var index = _projects.FindIndex(p => p.Id == id);
            if (index < 0) return null;

            var updated = project with { Id = id };
            _projects[index] = updated;
            return updated;
        }
    }

    public bool Remove(int id)
    {
        lock (_lock) return _projects.RemoveAll(p => p.Id == id) > 0;
    }
}
