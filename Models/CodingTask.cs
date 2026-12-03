namespace AIOrchestator.Models;
using System.Text.Json.Serialization;

public class CodingTask
{
    [JsonInclude]
    public Guid Id { get; private set; }
    [JsonInclude]
    public string Name { get; private set; }
    [JsonInclude]
    public string Description { get; private set; }
    [JsonInclude]
    public string UserStory { get; private set; }
    [JsonInclude]
    public List<string> Requirements { get; private set; }
    [JsonInclude]
    public List<string> AcceptanceCriteria { get; private set; }
    [JsonInclude]
    public string Repository { get; private set; }
    [JsonInclude]
    public List<string> TestInstructions { get; private set; }
    [JsonInclude]
    public CodingTaskStatus Status { get; private set; }
    [JsonInclude]
    public DateTime CreatedAt { get; private set; }
    [JsonInclude]
    public DateTime? StartedAt { get; private set; }
    [JsonInclude]
    public DateTime? CompletedAt { get; private set; }
    [JsonInclude]
    public string AssignedAgent { get; private set; }

    public CodingTask(
        string name,
        string description,
        string userStory,
        List<string> requirements,
        List<string> acceptanceCriteria,
        string repository,
        List<string> testInstructions,
        string assignedAgent)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        UserStory = userStory;
        Requirements = requirements;
        AcceptanceCriteria = acceptanceCriteria;
        Repository = repository;
        AssignedAgent = assignedAgent;
        Status = CodingTaskStatus.Pending;
        TestInstructions = testInstructions;
        CreatedAt = DateTime.UtcNow;
    }

    [JsonConstructor]
    private CodingTask()
    {
        
    }

    public bool TryStart()
    {
        if (Status != CodingTaskStatus.Pending)
            return false;

        Status = CodingTaskStatus.Running;
        StartedAt = DateTime.UtcNow;

        return true;
    }

    public bool TryComplete()
    {
        if (Status != CodingTaskStatus.Running)
            return false;

        Status = CodingTaskStatus.Completed;
        CompletedAt = DateTime.UtcNow;

        return true;
    }

    public bool TryFail()
    {
        if (Status != CodingTaskStatus.Running)
            return false;

        Status = CodingTaskStatus.Failed;
        CompletedAt = DateTime.UtcNow;

        return true;
    }
}