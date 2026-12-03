using AIOrchestator.Models;

namespace AIOrchestator.Services;

public class CodexRunner
{
    private readonly string _codexPath;
    private readonly ProcessRunner _processRunner;

    public CodexRunner(
        string codexPath,
        ProcessRunner processRunner)
    {
        _codexPath = codexPath;
        _processRunner = processRunner;
    }

    public Task<ExecutionResult> RunAsync(
        CodingTask task,
        string workingDirectory,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        string prompt = PromptBuilder.BuildPrompt(task);

        string[] arguments =
        {
            "--ask-for-approval",
            "never",
            "exec",
            "--sandbox",
            "workspace-write",
            prompt
        };

        return _processRunner.RunAsync(
            _codexPath,
            arguments,
            workingDirectory,
            timeout,
            cancellationToken
        );
    }
}