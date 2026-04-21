# Task Tracker CLI

A lightweight Command Line Interface (CLI) application built in C# to help you manage and track your daily tasks. This project was built to fulfill the [roadmap.sh Task Tracker project](https://roadmap.sh/projects/task-tracker) challenge. 

Task Tracker allows you to easily add, update, delete, and list tasks with a simple set of commands. Your tasks are securely stored locally in a `Tasks.json` file.


## Features

- **Add new tasks**: Quickly add tasks to your list.
- **Update tasks**: Update tasks' statuses (`todo`, `in progress`, `done`) or descriptions.
- **Delete tasks**: Remove a specific task using its ID, or clear all tasks at once.
- **List tasks**: View all tasks or filter them by their status.
- **Persistent storage**: Tasks are saved automatically to `Tasks.json`.

## Requirements

- .NET SDK (to build and run the project)

## Usage

You can run the application by executing the compiled binary or using the `dotnet run` command followed by the action and its arguments:

```bash
dotnet run -- [command] [arguments]
```

### Commands

#### 1. Add a Task
Add a new task to your tracker. 
```bash
dotnet run -- add "Task description"
```
*Note: Make sure to wrap your description in double quotes.*

#### 2. Update a Task
You can update either the `status` or the `description` of an existing task using its ID.

**Update Description:**
```bash
dotnet run -- update <task_id> description "New task description"
```

**Update Status:**
Supported statuses are `todo`, `in progress`, and `done`.
```bash
dotnet run -- update <task_id> status "in progress"
```

#### 3. Delete a Task
Delete a single task by its ID or clear all tasks from the list.

**Delete by ID:**
```bash
dotnet run -- delete <task_id>
```

**Clear all tasks:**
```bash
dotnet run -- delete all
```

#### 4. List Tasks
List all tasks, or filter them based on their status.

**List all tasks:**
```bash
dotnet run -- list
```

**List tasks by status:**
```bash
dotnet run -- list "todo"
dotnet run -- list "in progress"
dotnet run -- list "done"
```

## Project Structure

- `Program.cs`: The main entry point containing the CLI argument parsing and command execution logic.
- `utilities.cs`: Contains the `Task` model and `Tools` class for JSON serialization/deserialization and task modifications.
- `Tasks.json`: (Generated on first run) The local file where task data is persisted.

## License

This project is open-source and available under the MIT License.
