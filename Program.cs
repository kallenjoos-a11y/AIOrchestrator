using AIOrchestator.Models;
using AIOrchestator.Services;

TaskStorage storage = new TaskStorage("tasks.json");
TaskQueue queue = new TaskQueue(storage);


await TestCodexRunner();
bool running = false;

while (running)
{
    Console.Clear();
    Console.WriteLine("=== AI Orchestrator ===");
    Console.WriteLine("1. Create a task");
    Console.WriteLine("2. View all tasks");
    Console.WriteLine("3. View pending tasks");
    Console.WriteLine("4. View task details");
    Console.WriteLine("5. Exit");
    Console.Write("\nSelect an option: ");

    switch (Console.ReadLine())
    {
        case "1":
            CreateTask();
            break;

        case "2":
            ViewAllTasks();
            break;

        case "3":
            ViewPendingTasks();
            break;

        case "4":
            ViewTaskDetails();
            break;

        case "5":
        case null:
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }

    if (running)
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}


void CreateTask()
{
    Console.WriteLine("\n=== Create a Coding Task ===");

    Console.Write("Task name: ");
    string name = Console.ReadLine() ?? string.Empty;

    Console.Write("Description: ");
    string description = Console.ReadLine() ?? string.Empty;

    Console.Write("User story: ");
    string userStory = Console.ReadLine() ?? string.Empty;

    List<string> requirements = ReadList("Requirements");

    List<string> acceptanceCriteria = ReadList("Acceptance criteria");

    Console.Write("Repository: ");
    string repository = Console.ReadLine() ?? string.Empty;

    List<string> testInstructions = ReadList("Test instructions");

    Console.Write("Assigned AI agent: ");
    string assignedAgent = Console.ReadLine() ?? string.Empty;

    CodingTask task = new CodingTask(
        name,
        description,
        userStory,
        requirements,
        acceptanceCriteria,
        repository,
        testInstructions,
        assignedAgent
    );

    queue.AddTask(task);

    Console.WriteLine("\nTask created successfully!");
    Console.WriteLine($"Task ID: {task.Id}");
}

void ViewAllTasks()
{
    IReadOnlyList<CodingTask> tasks = queue.GetAllTasks();

    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks found.");
        return;
    }

    foreach (CodingTask task in tasks)
    {
        DisplayTask(task);
    }
}

void DisplayTask(CodingTask task)
{
    Console.WriteLine("\n" + new string('=', 60));
    Console.WriteLine($"TASK: {task.Name}");
    Console.WriteLine(new string('=', 60));

    Console.WriteLine($"ID:             {task.Id}");
    Console.WriteLine($"Status:         {task.Status}");
    Console.WriteLine($"Assigned Agent: {task.AssignedAgent}");
    Console.WriteLine($"Repository:     {task.Repository}");
    Console.WriteLine($"Created At:     {task.CreatedAt:u}");
    Console.WriteLine($"Started At:     {task.StartedAt?.ToString("u") ?? "Not started"}");
    Console.WriteLine($"Completed At:   {task.CompletedAt?.ToString("u") ?? "Not finished"}");

    Console.WriteLine($"\nDescription:\n{task.Description}");
    Console.WriteLine($"\nUser Story:\n{task.UserStory}");

    DisplayList("Requirements", task.Requirements);
    DisplayList("Acceptance Criteria", task.AcceptanceCriteria);
    DisplayList("Test Instructions", task.TestInstructions);

    Console.WriteLine(new string('=', 60));
}

void DisplayList(string title, IReadOnlyList<string> items)
{
    Console.WriteLine($"\n{title}:");

    if (items.Count == 0)
    {
        Console.WriteLine("  None specified.");
        return;
    }

    for (int i = 0; i < items.Count; i++)
    {
        Console.WriteLine($"  {i + 1}. {items[i]}");
    }
}

void ViewPendingTasks()
{
    IReadOnlyList<CodingTask> tasks = queue.GetPendingTasks();

    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks found.");
        return;
    }

    foreach (CodingTask task in tasks)
    {
        DisplayTask(task);
    }
}

void ViewTaskDetails()
{
    IReadOnlyList<CodingTask> tasks = queue.GetAllTasks();

    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks found.");
        return;
    }

    Console.WriteLine("\n=== View Task Details ===\n");

    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine(
            $"{i + 1}. {tasks[i].Name} [{tasks[i].Status}]");
    }

    Console.Write("\nSelect a task (0 to cancel): ");

    if (!int.TryParse(Console.ReadLine(), out int selection))
    {
        Console.WriteLine("Invalid input. Please enter a number.");
        return;
    }

    if (selection == 0)
        return;

    if (selection < 1 || selection > tasks.Count)
    {
        Console.WriteLine("Invalid task selection.");
        return;
    }

    CodingTask selectedTask = tasks[selection - 1];

    DisplayTask(selectedTask);
}

List<string> ReadList(string title)
{
    List<string> items = new();

    Console.WriteLine($"\n{title} (press Enter on an empty line to finish):");

    while (true)
    {
        Console.Write($"{items.Count + 1}. ");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
            break;

        items.Add(input.Trim());
    }

    return items;
}

async Task TestCodexRunner()
{
    CodingTask task = new CodingTask(
        "Implement calculator power operation",
        "Add a Power method to the Calculator class.",
        "As a user, I want to raise numbers to a power.",
        new List<string>
        {
            "Implement a Power method.",
            "Update Program.cs to demonstrate it."
        },
        new List<string>
        {
            "Power(2, 3) returns 8.",
            "Power(5, 0) returns 1."
        },
        "codex-test",
        new List<string>
        {
            "Build the application.",
            "Run the application and verify the results."
        },
        "Developer"
    );

    string home = Environment.GetFolderPath(
        Environment.SpecialFolder.UserProfile);

    string codexPath = Path.Combine(
        home, ".npm-global", "bin", "codex");

    string workspacePath = Path.Combine(
        home, "agent-workspaces", "codex-test");

    CodexRunner runner = new CodexRunner(codexPath);

    Console.WriteLine("Starting Codex execution...");

    ExecutionResult result = await runner.RunAsync(
        task,
        workspacePath,
        TimeSpan.FromMinutes(10)
    );

    Console.WriteLine("\n=== Execution Results ===");
    Console.WriteLine($"Success: {result.Success}");
    Console.WriteLine($"Exit code: {result.ExitCode}");
    Console.WriteLine($"Duration: {result.Duration}");
    Console.WriteLine($"Timed out: {result.TimedOut}");
    Console.WriteLine($"Cancelled: {result.Cancelled}");

    Console.WriteLine("\n=== Standard Output ===");
    Console.WriteLine(result.StandardOutput);

    Console.WriteLine("\n=== Standard Error ===");
    Console.WriteLine(result.StandardError);
}