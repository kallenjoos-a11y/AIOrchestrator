using System.Text.Json;
using AIOrchestator.Models;

namespace AIOrchestator.Services;

public class TaskWorker
{
    private readonly TaskQueue _queue;
    private readonly CodexRunner _runner;

    public TaskWorker(TaskQueue queue, CodexRunner runner)
    {
        _queue = queue;
        _runner = runner;
    }

    public async Task<bool> ProcessNextTaskAsync()
    {
        CodingTask? task = _queue.GetNextTask();

        if (task == null)
        {
            Console.WriteLine("No pending tasks");
            return false;
        }

        string? workspace = ResolveWorkspace(task.Repository);

        if (workspace == null)
        {
            Console.WriteLine("Repository is not authorized or does not exist.");
            return false;
        }

        if (!_queue.TryStartTask(task.Id))
        {
            Console.WriteLine("Unable to start task.");
            return false;
        }

        try
        {
            Console.WriteLine($"Executing task: {task.Name}");

            ExecutionResult result = await _runner.RunAsync(
                task,
                workspace,
                TimeSpan.FromMinutes(15)
            );
            
            SaveExecutionResult(task, result);
            
            if (result.Success)
            {
                _queue.TryCompleteTask(task.Id);
                Console.WriteLine("Codex execution completed.");
            }
            else
            {
                _queue.TryFailTask(task.Id);
                Console.WriteLine("Codex execution failed.");
            }
        }
        catch (Exception ex)
        {
            _queue.TryFailTask(task.Id);
            Console.WriteLine($"Execution error: {ex.Message}");
        }

        return true;
    }
    
    private string? ResolveWorkspace(string repository)
    {
        if (repository != "codex-test" && repository != "expense-tracker")
            return null;

        string home = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        string workspace = Path.Combine(
            home,
            "agent-workspaces",
            repository
        );

        return Directory.Exists(workspace) ? workspace : null;
    }
    
    private void SaveExecutionResult(
        CodingTask task,
        ExecutionResult result)
    {
        Directory.CreateDirectory("logs");

        string filePath = Path.Combine(
            "logs",
            $"{task.Id}.json"
        );

        string json = JsonSerializer.Serialize(
            result,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }
        );

        File.WriteAllText(filePath, json);
    }
}