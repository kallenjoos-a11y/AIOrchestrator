using System.Diagnostics;
using AIOrchestator.Models;

namespace AIOrchestator.Services;

public class CodexRunner
{
    private readonly string _codexPath;

    public CodexRunner(string codexPath)
    {
        _codexPath = codexPath;
    }

    public async Task<ExecutionResult> RunAsync(
        CodingTask task,
        string workingDirectory,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        string prompt = PromptBuilder.BuildPrompt(task);

        ProcessStartInfo startInfo = new()
        {
            FileName = _codexPath,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add("--ask-for-approval");
        startInfo.ArgumentList.Add("never");
        startInfo.ArgumentList.Add("exec");
        startInfo.ArgumentList.Add("--sandbox");
        startInfo.ArgumentList.Add("workspace-write");
        startInfo.ArgumentList.Add(prompt);

        using Process process = new()
        {
            StartInfo = startInfo
        };

        using CancellationTokenSource timeoutSource = new(timeout);

        using CancellationTokenSource linkedSource =
            CancellationTokenSource.CreateLinkedTokenSource(
                timeoutSource.Token,
                cancellationToken
            );

        DateTime startedAt = DateTime.UtcNow;

        linkedSource.Token.ThrowIfCancellationRequested();

        process.Start();

        Task<string> outputTask =
            process.StandardOutput.ReadToEndAsync();

        Task<string> errorTask =
            process.StandardError.ReadToEndAsync();

        bool timedOut = false;
        bool cancelled = false;

        try
        {
            await process.WaitForExitAsync(linkedSource.Token);
        }
        catch (OperationCanceledException)
        {
            cancelled = cancellationToken.IsCancellationRequested;
            timedOut = !cancelled &&
                       timeoutSource.IsCancellationRequested;

            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }

            await process.WaitForExitAsync();
        }

        await Task.WhenAll(outputTask, errorTask);

        return new ExecutionResult
        {
            ExitCode = process.ExitCode,
            StandardOutput = await outputTask,
            StandardError = await errorTask,
            StartedAt = startedAt,
            CompletedAt = DateTime.UtcNow,
            TimedOut = timedOut,
            Cancelled = cancelled
        };
    }
}