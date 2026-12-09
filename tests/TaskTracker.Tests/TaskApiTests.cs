using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskTracker;

namespace TaskTracker.Tests;

public sealed class TaskApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();
    private readonly HttpClient _client;

    public TaskApiTests()
    {
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task CreateTaskTrimsTitleAndDefaultsToOpen()
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new { title = "  Ship the demo  " });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.NotNull(task);
        Assert.Equal("Ship the demo", task.Title);
        Assert.False(task.IsComplete);
        Assert.NotEqual(Guid.Empty, task.Id);

        var stored = await _client.GetFromJsonAsync<TaskItem>(response.Headers.Location);
        Assert.Equal(task, stored);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t ")]
    public async Task CreateTaskRejectsBlankTitles(string? title)
    {
        var response = await _client.PostAsJsonAsync("/api/tasks", new { title });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty((await _client.GetFromJsonAsync<TaskItem[]>("/api/tasks"))!);
    }

    [Theory]
    [InlineData(201)]
    [InlineData(1000)]
    public async Task CreateTaskRejectsOverlongTitlesWithoutChangingExistingTasks(int length)
    {
        var existingResponse = await _client.PostAsJsonAsync("/api/tasks", new { title = "Keep this task" });
        var existing = await existingResponse.Content.ReadFromJsonAsync<TaskItem>();

        var response = await _client.PostAsJsonAsync("/api/tasks", new { title = new string('a', length) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("title", problem.Errors.Keys);
        var tasks = await _client.GetFromJsonAsync<TaskItem[]>("/api/tasks");
        Assert.NotNull(tasks);
        Assert.Equal(existing, Assert.Single(tasks));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(200)]
    public async Task CreateTaskAppliesLengthLimitAfterTrimming(int length)
    {
        var title = new string('a', length);

        var response = await _client.PostAsJsonAsync("/api/tasks", new { title = $"  {title} \t" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var task = await response.Content.ReadFromJsonAsync<TaskItem>();
        Assert.NotNull(task);
        Assert.Equal(title, task.Title);
    }

    [Fact]
    public async Task ListTasksReturnsCreatedTasks()
    {
        await _client.PostAsJsonAsync("/api/tasks", new { title = "First task" });
        await _client.PostAsJsonAsync("/api/tasks", new { title = "Second task" });

        var tasks = await _client.GetFromJsonAsync<TaskItem[]>("/api/tasks");

        Assert.NotNull(tasks);
        Assert.Equal(2, tasks.Length);
        Assert.Contains(tasks, task => task.Title == "First task");
        Assert.Contains(tasks, task => task.Title == "Second task");
    }

    [Fact]
    public async Task TaskCanBeCompletedAndReopened()
    {
        var created = await _client.PostAsJsonAsync("/api/tasks", new { title = "Review the PR" });
        var location = created.Headers.Location;

        var completed = await _client.PutAsJsonAsync(location, new { isComplete = true });
        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        Assert.True((await completed.Content.ReadFromJsonAsync<TaskItem>())!.IsComplete);

        var reopened = await _client.PutAsJsonAsync(location, new { isComplete = false });
        Assert.Equal(HttpStatusCode.OK, reopened.StatusCode);
        Assert.False((await reopened.Content.ReadFromJsonAsync<TaskItem>())!.IsComplete);
    }

    [Fact]
    public async Task DeletedTaskIsNoLongerAvailable()
    {
        var created = await _client.PostAsJsonAsync("/api/tasks", new { title = "Temporary task" });
        var location = created.Headers.Location;

        var deleted = await _client.DeleteAsync(location);

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(location)).StatusCode);
        Assert.Empty((await _client.GetFromJsonAsync<TaskItem[]>("/api/tasks"))!);
    }

    [Fact]
    public async Task MissingTasksReturnNotFound()
    {
        var path = $"/api/tasks/{Guid.NewGuid()}";

        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(path)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await _client.PutAsJsonAsync(path, new { isComplete = true })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync(path)).StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
