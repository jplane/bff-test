namespace TaskTracker;

public sealed record TaskItem(Guid Id, string Title, bool IsComplete);

public sealed class TaskStore
{
    private readonly Dictionary<Guid, TaskItem> _tasks = [];
    private readonly Lock _lock = new();

    public TaskItem[] GetAll()
    {
        lock (_lock)
        {
            return _tasks.Values.ToArray();
        }
    }

    public TaskItem? Get(Guid id)
    {
        lock (_lock)
        {
            return _tasks.GetValueOrDefault(id);
        }
    }

    public TaskItem Create(string title)
    {
        var task = new TaskItem(Guid.NewGuid(), title, false);
        lock (_lock)
        {
            _tasks.Add(task.Id, task);
        }

        return task;
    }

    public TaskItem? SetComplete(Guid id, bool isComplete)
    {
        lock (_lock)
        {
            if (!_tasks.TryGetValue(id, out var task))
            {
                return null;
            }

            var updated = task with { IsComplete = isComplete };
            _tasks[id] = updated;
            return updated;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            return _tasks.Remove(id);
        }
    }
}
