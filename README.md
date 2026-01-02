# Task Reminder Manager

A simple console-based task management application built with C# and .NET 8.0. This application allows users to create, view, update, and delete tasks with due dates and priority levels.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat&logo=csharp)
![License](https://img.shields.io/badge/License-MIT-green.svg)

## 📋 Table of Contents

- [Features](#-features)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Usage](#-usage)
- [Project Structure](#-project-structure)
- [API Documentation](#-api-documentation)
- [Examples](#-examples)
- [Contributing](#-contributing)
- [License](#-license)

## ✨ Features

- **Add Tasks**: Create new tasks with title, description, due date, and priority
- **View Tasks**: Display all tasks with their current status
- **Update Tasks**: Mark tasks as completed
- **Delete Tasks**: Remove tasks from the list
- **Overdue Detection**: View all tasks that are past their due date
- **Priority Management**: Assign priority levels to tasks

## 🔧 Prerequisites

Before running this application, ensure you have the following installed:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A code editor (Visual Studio, VS Code, or Rider recommended)

## 📥 Installation

1. **Clone the repository**

   ```bash
   git clone https://github.com/yourusername/TaskReminderManager.git
   cd TaskReminderManager
   ```

2. **Restore dependencies**

   ```bash
   dotnet restore
   ```

3. **Build the project**

   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

## 🚀 Usage

When you run the application, you'll see a menu with the following options:

```
1. Add Task
2. View Tasks
3. Update Task
4. Delete Task
5. View Overdue Tasks
6. Exit
```

### Menu Options

| Option                    | Description                                                              |
| ------------------------- | ------------------------------------------------------------------------ |
| **1. Add Task**           | Create a new task by entering title, description, due date, and priority |
| **2. View Tasks**         | Display all tasks with their ID, title, and status                       |
| **3. Update Task**        | Mark a task as completed by entering its ID                              |
| **4. Delete Task**        | Remove a task by entering its ID                                         |
| **5. View Overdue Tasks** | Show all tasks that are past their due date and not completed            |
| **6. Exit**               | Close the application                                                    |

### Date Format

When entering due dates, use the format: `yyyy-MM-dd`

**Example:** `2026-01-15` for January 15, 2026

## 📁 Project Structure

```
TaskReminderManager/
├── Program.cs                    # Application entry point and main menu
├── TaskReminderManager.csproj    # Project configuration file
├── TaskReminderManager.sln       # Solution file
├── README.md                     # This documentation file
├── Models/
│   └── TaskItem.cs               # Task entity model
├── Services/
│   └── TaskManager.cs            # Task management service
├── bin/                          # Compiled binaries
└── obj/                          # Build artifacts
```

## 📖 API Documentation

### Models

#### TaskItem

The `TaskItem` class represents a single task in the system.

```csharp
namespace TaskReminderManager.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
    }
}
```

| Property      | Type       | Description                                    |
| ------------- | ---------- | ---------------------------------------------- |
| `Id`          | `int`      | Unique identifier for the task                 |
| `Title`       | `string`   | The title/name of the task                     |
| `Description` | `string`   | Detailed description of the task               |
| `DueDate`     | `DateTime` | The deadline for the task                      |
| `Priority`    | `string`   | Priority level (e.g., "High", "Medium", "Low") |
| `Status`      | `string`   | Current status ("Pending" or "Completed")      |

#### TaskItem Methods

| Method              | Return Type | Description                                                       |
| ------------------- | ----------- | ----------------------------------------------------------------- |
| `MarkAsCompleted()` | `void`      | Sets the task status to "Completed"                               |
| `IsOverdue()`       | `bool`      | Returns `true` if the task is not completed and past its due date |

### Services

#### TaskManager

The `TaskManager` class provides all task management operations.

```csharp
namespace TaskReminderManager.Services
{
    public class TaskManager
    {
        public void AddTask();
        public void ViewTasks();
        public void UpdateTask();
        public void DeleteTask();
        public void ViewOverdueTasks();
    }
}
```

| Method               | Description                                                   |
| -------------------- | ------------------------------------------------------------- |
| `AddTask()`          | Prompts user for task details and adds a new task to the list |
| `ViewTasks()`        | Displays all tasks with their ID, title, and status           |
| `UpdateTask()`       | Prompts for task ID and marks the task as completed           |
| `DeleteTask()`       | Prompts for task ID and removes the task from the list        |
| `ViewOverdueTasks()` | Displays all tasks that are overdue                           |

## 💡 Examples

### Adding a New Task

```
1. Add Task
Enter Task Title: Complete project documentation
Enter Description: Write README and API documentation for the project
Enter Due Date (yyyy-MM-dd): 2026-01-10
Enter Priority: High
Task added successfully!
```

### Viewing All Tasks

```
2. View Tasks
1 - Complete project documentation - Pending
2 - Review code changes - Completed
3 - Fix bug #123 - Pending
```

### Marking a Task as Completed

```
3. Update Task
Enter Task ID: 1
Task marked as completed
```

### Deleting a Task

```
4. Delete Task
Enter Task ID: 3
Task deleted
```

### Viewing Overdue Tasks

```
5. View Overdue Tasks
Fix bug #123
Submit weekly report
```

## 🔮 Future Enhancements

- [ ] Data persistence (save tasks to file/database)
- [ ] Task categories/labels
- [ ] Search and filter functionality
- [ ] Recurring tasks
- [ ] Email/notification reminders
- [ ] Export tasks to CSV/JSON
- [ ] Multi-user support

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a new branch (`git checkout -b feature/YourFeature`)
3. Make your changes
4. Commit your changes (`git commit -m 'Add some feature'`)
5. Push to the branch (`git push origin feature/YourFeature`)
6. Open a Pull Request

### Code Style Guidelines

- Use meaningful variable and method names
- Add XML documentation comments to public methods
- Follow C# naming conventions (PascalCase for public members, camelCase for private fields)
- Keep methods focused and single-purpose

## 🐛 Known Issues

- Tasks are not persisted between application sessions
- Date parsing does not validate input format
- No confirmation prompt before deleting tasks

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👤 Author

**Mohamed Medhat**

- GitHub: [@Muhmmedmedhat0](https://github.com/Muhmmedmedhat0)

## 🙏 Acknowledgments

- .NET Documentation
- C# Programming Guide
- Community contributors

---

⭐ Star this repository if you find it helpful!
