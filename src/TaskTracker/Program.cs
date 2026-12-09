using TaskTracker;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskStore>();
builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/tasks", (TaskStore store) => Results.Ok(store.GetAll()));

app.MapPost("/api/tasks", (CreateTaskRequest request, TaskStore store) =>
{
    var title = request.Title?.Trim();
    if (string.IsNullOrEmpty(title))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["title"] = ["Enter a task title."]
        });
    }

    if (title.Length > 200)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["title"] = ["Task titles must be 200 characters or fewer."]
        });
    }

    var task = store.Create(title);
    return Results.Created($"/api/tasks/{task.Id}", task);
});

app.MapGet("/api/tasks/{id:guid}", (Guid id, TaskStore store) =>
    store.Get(id) is { } task ? Results.Ok(task) : Results.NotFound());

app.MapPut("/api/tasks/{id:guid}", (Guid id, UpdateTaskRequest request, TaskStore store) =>
    store.SetComplete(id, request.IsComplete) is { } task
        ? Results.Ok(task)
        : Results.NotFound());

app.MapDelete("/api/tasks/{id:guid}", (Guid id, TaskStore store) =>
    store.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();

public sealed record CreateTaskRequest(string? Title);
public sealed record UpdateTaskRequest(bool IsComplete);

public partial class Program { }
