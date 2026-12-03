namespace AIOrchestator.Services;
using Models;

public class TaskQueue
{
    private readonly List<CodingTask> _tasks;
    private readonly TaskStorage _storage;

    public TaskQueue(TaskStorage storage)
    {
        _storage = storage;
        _tasks = _storage.LoadTasks();
    }

    public void AddTask(CodingTask task)
    {
        _tasks.Add(task);
        _storage.SaveTasks(_tasks);
    }

    public CodingTask? GetNextTask()
    {
        return _tasks.FirstOrDefault(task => task.Status == CodingTaskStatus.Pending);
    }

    public IReadOnlyList<CodingTask> GetAllTasks()
    {
        return _tasks.AsReadOnly();
    }

    public CodingTask? GetTaskById(Guid id)
    {
        return _tasks.FirstOrDefault(task => task.Id == id);
    }

    public IReadOnlyList<CodingTask> GetPendingTasks()
    {
        return _tasks.Where(task => task.Status == CodingTaskStatus.Pending).ToList();
    }
    
    public bool TryStartTask(Guid id)
    {
        return TryTransitionTask(id, task => task.TryStart());
    }

    public bool TryCompleteTask(Guid id)
    {
        return TryTransitionTask(id, task => task.TryComplete());
    }

    public bool TryFailTask(Guid id)
    {
        return TryTransitionTask(id, task => task.TryFail());
    }
    
    private bool TryTransitionTask(Guid id, Func<CodingTask, bool> transition)
    {
        CodingTask? task = GetTaskById(id);

        if (task == null)
            return false;

        if (!transition(task))
            return false;

        _storage.SaveTasks(_tasks);
        return true;
    }
}