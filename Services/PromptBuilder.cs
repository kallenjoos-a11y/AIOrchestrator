namespace AIOrchestator.Services;
using Models;
using System.Text;

public class PromptBuilder
{
    public static string BuildPrompt(CodingTask task)
    {
        StringBuilder builder = new();

        builder.AppendLine($"TASK: {task.Name}");
        builder.AppendLine();

        builder.AppendLine("OBJECTIVE:");
        builder.AppendLine(task.Description);
        builder.AppendLine();

        builder.AppendLine("USER STORY:");
        builder.AppendLine(task.UserStory);
        builder.AppendLine();

        AppendList(builder, "REQUIREMENTS", task.Requirements);
        AppendList(builder, "ACCEPTANCE CRITERIA", task.AcceptanceCriteria);
        AppendList(builder, "TEST INSTRUCTIONS", task.TestInstructions);

        builder.AppendLine("EXECUTION RULES:");
        builder.AppendLine("- Make only changes relevant to this task.");
        builder.AppendLine("- Do not modify unrelated files.");
        builder.AppendLine("- Do not commit or push changes.");
        builder.AppendLine("- Do not remove or weaken existing tests.");
        builder.AppendLine("- Report failures and unresolved issues.");
        builder.AppendLine("- Do not claim tests passed unless they were executed.");
        builder.AppendLine("- Summarize the changes made.");
        builder.AppendLine("- Follow applicable AGENTS.md instructions.");
        builder.AppendLine("- Inspect relevant files before making changes.");
        builder.AppendLine("- Reuse existing patterns and utilities where possible.");
        builder.AppendLine("- Search targeted files before exploring the entire repository.");
        builder.AppendLine("- Avoid unnecessary refactoring or new dependencies.");
        builder.AppendLine("- Do not invent APIs, classes, or methods. Verify they exist.");
        builder.AppendLine("- Report missing information instead of making unsupported assumptions.");
        builder.AppendLine("- Keep the final summary concise and evidence-based.");
        builder.AppendLine("- Include changed files, verification results, and unresolved issues.");

        return builder.ToString();
    }

    private static void AppendList(
        StringBuilder builder, 
        string title, 
        IReadOnlyList<string> items)
    {
        builder.AppendLine($"{title}:");

        if (items.Count == 0)
        {
            builder.AppendLine("None specified.");
        }
        else
        {
            for (int i = 0; i < items.Count; i++)
            {
                builder.AppendLine($"{i + 1}. {items[i]}");
            }
        }

        builder.AppendLine();
    }
}