using System;
using TaskReminderManager.Services;

namespace TaskReminderManager {
  class Program {
    static void Main(string[] args) {
      TaskManager manager = new TaskManager();
      bool exit = false;

      while (!exit) {
        Console.WriteLine("\n1. Add Task");
        Console.WriteLine("2. View Tasks");
        Console.WriteLine("3. Update Task");
        Console.WriteLine("4. Delete Task");
        Console.WriteLine("5. View Overdue Tasks");
        Console.WriteLine("6. Exit");

        string choice = Console.ReadLine();

        switch (choice) {
          case "1":
            manager.AddTask();
            break;
          case "2":
            manager.ViewTasks();
            break;
          case "3":
            manager.UpdateTask();
            break;
          case "4":
            manager.DeleteTask();
            break;
          case "5":
            manager.ViewOverdueTasks();
            break;
          case "6":
            exit = true;
            break;
        }
      }
    }
  }
}
