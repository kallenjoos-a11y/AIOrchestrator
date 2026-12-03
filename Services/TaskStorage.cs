using System.Text.Json;
using System.Text.Json.Serialization;
using AIOrchestator.Models;

namespace AIOrchestator.Services;

public class TaskStorage
{
    private readonly string _filePath;

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public TaskStorage(string filePath)
    {
        _filePath = filePath;
    }

    public void SaveTasks(IReadOnlyList<CodingTask> tasks)
    {
        string json = JsonSerializer.Serialize(tasks, _options);

        File.WriteAllText(_filePath, json);
    }

    public List<CodingTask> LoadTasks()
    {
        if (!File.Exists(_filePath))
            return new List<CodingTask>();

        string json = File.ReadAllText(_filePath);

        return JsonSerializer.Deserialize<List<CodingTask>>(
                   json, _options)
               ?? throw new JsonException("Invalid task data.");
    }
}