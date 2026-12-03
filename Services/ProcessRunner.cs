using System.Diagnostics;
using AIOrchestator.Models;

namespace AIOrchestator.Services;

public class ProcessRunner
{
    public async Task<ExecutionResult> RunAsync(
        string executable,
        IEnumerable<string> arguments,
        string workingDirectory,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = executable,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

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

            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
            catch (InvalidOperationException) when (process.HasExited)
            {
                // The process exited before we could terminate it.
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