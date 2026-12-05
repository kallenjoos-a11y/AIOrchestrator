# AIOrchestator
# AI Orchestrator

AI Orchestrator is a C# application designed to automate software development tasks using AI coding agents. The application allows users to submit structured coding tasks containing descriptions, user stories, requirements, acceptance criteria, and testing instructions.

Tasks are stored in a persistent JSON queue and executed using OpenAI's Codex CLI. The application tracks task statuses, captures execution results, and saves logs for later review.

The application runs on a dedicated Ubuntu server that can be accessed remotely using SSH and Tailscale. The long-term goal of this project is to create a system where multiple specialized AI agents can independently implement, test, and review software.

## Instructions for Build and Use

Steps to build and/or run the software:

1. Install the .NET 10 SDK, Git, Node.js, and npm.
2. Install Codex CLI using `npm install -g @openai/codex`.
3. Authenticate Codex CLI using `codex login`.
4. Clone the AIOrchestrator GitHub repository.
5. Navigate to the solution directory and run `dotnet build`.
6. Create an authorized Git repository inside the `agent-workspaces` directory in your home directory.
7. Ensure the repository name is authorized in the TaskWorker class and that the configured Codex executable path is correct.
8. Run the application using `dotnet run --project AIOrchestator/AIOrchestator.csproj`.

Instructions for using the software:

1. Select the option to create a new coding task.
2. Enter the task name, description, user story, requirements, acceptance criteria, repository, test instructions, and assigned agent.
3. View the pending tasks to verify that the task was successfully added to the queue.
4. Select the option to process the next pending task.
5. Wait for Codex to finish executing the task.
6. View the task details to determine its execution status.
7. Review the execution results stored in the `logs` directory.
8. Independently review and test the generated code in the repository.

Tasks and their statuses are automatically saved to a JSON file, allowing them to persist between application restarts.

## Development Environment

To recreate the development environment, you need the following software and/or libraries with the specified versions:

* C# and .NET 10 SDK
* JetBrains Rider
* Ubuntu Server 26.04 LTS (AMD64)
* Node.js v22.22.1
* npm 9.2.0
* OpenAI Codex CLI 0.172.0
* Git and GitHub
* GitHub CLI
* OpenSSH
* Tailscale
* Docker Engine 29.10.1 and Docker Compose (installed for future containerized execution)
* System.Text.Json — built-in .NET library for JSON serialization and deserialization
* System.Diagnostics — built-in .NET library for external process management
* System.Threading.Tasks — built-in .NET library for asynchronous programming

## Useful Websites to Learn More

I found these websites useful in developing this software:

* [Ubuntu Server Documentation](https://documentation.ubuntu.com/server/)
* [Microsoft C# Documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
* [.NET Process Class Documentation](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process)
* [JSON Serialization in .NET](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview)
* [Asynchronous Programming in C#](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/)
* [OpenAI Codex Documentation](https://developers.openai.com/codex/)
* [Codex AGENTS.md Documentation](https://developers.openai.com/codex/guides/agents-md/)
* [Docker Documentation](https://docs.docker.com/)
* [Tailscale Documentation](https://tailscale.com/kb)
* [GitHub CLI Documentation](https://cli.github.com/manual/)
* [GitHub Deploy Keys](https://docs.github.com/en/authentication/connecting-to-github-with-ssh/managing-deploy-keys)

## Future Work

The following items I plan to fix, improve, and/or add to this project in the future:

* [ ] Complete independent automated build and test verification before marking tasks as completed.
* [ ] Implement a continuous background worker that processes pending tasks without user interaction.
* [ ] Configure the orchestrator to run automatically as a Linux system service.
* [ ] Implement multiple specialized AI agents with different responsibilities.
* [ ] Develop an aggressive testing agent named Aksel that identifies bugs and edge cases in existing code.
* [ ] Implement stronger execution isolation using restricted containers
