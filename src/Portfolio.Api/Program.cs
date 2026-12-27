using Portfolio.Api.Models;
using Portfolio.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ProjectStore>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Root – quick health/info endpoint so “/” does not 404
app.MapGet("/", () => Results.Ok(new
{
    name = "Portfolio-API",
    version = "1.0.0",
    docs = "/swagger"
}))
.WithTags("Health");

// GET /api/projects            → all projects
// GET /api/projects?tag=dotnet → filtered by tech tag
app.MapGet("/api/projects", (ProjectStore store, string? tag) =>
    Results.Ok(store.Search(tag)))
.WithName("GetProjects")
.WithTags("Projects");

// GET /api/projects/{id}
app.MapGet("/api/projects/{id:int}", (ProjectStore store, int id) =>
    store.Get(id) is { } project ? Results.Ok(project) : Results.NotFound())
.WithName("GetProject")
.WithTags("Projects");

// POST /api/projects
app.MapPost("/api/projects", (ProjectStore store, Project project) =>
{
    if (string.IsNullOrWhiteSpace(project.Name))
        return Results.BadRequest(new { error = "Name is required." });

    project = project with { Name = project.Name.Trim(), Tech = project.Tech ?? [] };

    var created = store.Add(project);
    return Results.Created($"/api/projects/{created.Id}", created);
})
.WithName("CreateProject")
.WithTags("Projects");

// PUT /api/projects/{id}
app.MapPut("/api/projects/{id:int}", (ProjectStore store, int id, Project project) =>
{
    if (string.IsNullOrWhiteSpace(project.Name))
        return Results.BadRequest(new { error = "Name is required." });

    project = project with { Name = project.Name.Trim(), Tech = project.Tech ?? [] };

    var updated = store.Update(id, project);
    return updated is null ? Results.NotFound() : Results.Ok(updated);
})
.WithName("UpdateProject")
.WithTags("Projects");

// DELETE /api/projects/{id}
app.MapDelete("/api/projects/{id:int}", (ProjectStore store, int id) =>
    store.Remove(id) ? Results.NoContent() : Results.NotFound())
.WithName("DeleteProject")
.WithTags("Projects");

app.Run();

// -------------------------------------------------------------------
// Record type used by the model (see Models/Project.cs)
record Project(int Id, string Name, string? Description, string[] Tech, string? DemoUrl, string? RepoUrl);
