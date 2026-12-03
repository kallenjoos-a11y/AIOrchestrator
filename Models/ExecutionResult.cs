namespace AIOrchestator.Models;

public class ExecutionResult
{
    public int? ExitCode { get; init; }
    public string StandardOutput { get; init; } = string.Empty;
    public string StandardError { get; init; } = string.Empty;

    public DateTime StartedAt { get; init; }
    public DateTime CompletedAt { get; init; }

    public bool TimedOut { get; init; }
    public bool Cancelled { get; init; }

    public TimeSpan Duration => CompletedAt - StartedAt;

    public bool Success =>
        ExitCode == 0 && !TimedOut && !Cancelled;
}