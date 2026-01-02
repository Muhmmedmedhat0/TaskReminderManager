using System;
using System.Collections.Generic;
using System.Linq;
using TaskReminderManager.Models;

namespace TaskReminderManager.Services {
  public class TaskManager {
    private List<TaskItem> tasks = new List<TaskItem>();
    private int nextId = 1;

    public void AddTask() {
      TaskItem task = new TaskItem();
      task.Id = nextId++;

      Console.Write("Enter Task Title: ");
      task.Title = Console.ReadLine();

      Console.Write("Enter Description: ");
      task.Description = Console.ReadLine();

      Console.Write("Enter Due Date (yyyy-MM-dd): ");
      task.DueDate = DateTime.Parse(Console.ReadLine());

      Console.Write("Enter Priority: ");
      task.Priority = Console.ReadLine();

      task.Status = "Pending";
      tasks.Add(task);

      Console.WriteLine("Task added successfully!");
    }

    public void ViewTasks() {
      foreach (var task in tasks) {
        Console.WriteLine($"{task.Id} - {task.Title} - {task.Status}");
      }
    }

    public void UpdateTask() {
      Console.Write("Enter Task ID: ");
      int id = int.Parse(Console.ReadLine());

      var task = tasks.FirstOrDefault(t => t.Id == id);
      if (task == null) {
        Console.WriteLine("Task not found");
        return;
      }

      task.MarkAsCompleted();
      Console.WriteLine("Task marked as completed");
    }

    public void DeleteTask() {
      Console.Write("Enter Task ID: ");
      int id = int.Parse(Console.ReadLine());

      var task = tasks.FirstOrDefault(t => t.Id == id);
      if (task != null) {
        tasks.Remove(task);
        Console.WriteLine("Task deleted");
      }
    }

    public void ViewOverdueTasks() {
      var overdue = tasks.Where(t => t.IsOverdue());
      foreach (var task in overdue) {
        Console.WriteLine(task.Title);
      }
    }
  }
}
