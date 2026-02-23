using System;
using System.Collections.Generic;

namespace ToDoApp
{
    class TaskItem
    {
        public string Description { get; set; }
        public bool IsCompleted { get; set; }

        public TaskItem(string description)
        {
            Description = description;
            IsCompleted = false;
        }

        public string Status()
        {
            return IsCompleted ? "Completed" : "Pending";
        }
    }

    class ToDoList
    {
        private List<TaskItem> tasks = new List<TaskItem>();

        public void AddTask(string description)
        {
            tasks.Add(new TaskItem(description));
            Console.WriteLine("Task added successfully!");
        }

        public void ViewTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks available.");
                return;
            }

            Console.WriteLine("\nYour Tasks:\n");

            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i].Description}");
                Console.WriteLine(tasks[i].Status());
                Console.WriteLine();
            }
        }

        public void MarkCompleted(int taskNumber)
        {
            if (taskNumber > 0 && taskNumber <= tasks.Count)
            {
                tasks[taskNumber - 1].IsCompleted = true;
                Console.WriteLine("Task marked as completed!");
            }
            else
            {
                Console.WriteLine("Invalid task number.");
            }
        }

        public void RemoveTask(int taskNumber)
        {
            if (taskNumber > 0 && taskNumber <= tasks.Count)
            {
                tasks.RemoveAt(taskNumber - 1);
                Console.WriteLine("Task removed successfully!");
            }
            else
            {
                Console.WriteLine("Invalid task number.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ToDoList todo = new ToDoList();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\nTO-DO LIST APP");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. View Tasks");
                Console.WriteLine("3. Mark Task as Completed");
                Console.WriteLine("4. Remove Task");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter task description: ");
                        string desc = Console.ReadLine();
                        todo.AddTask(desc);
                        break;

                    case "2":
                        todo.ViewTasks();
                        break;

                    case "3":
                        Console.Write("Enter task number to mark as completed: ");
                        int completeNum = int.Parse(Console.ReadLine());
                        todo.MarkCompleted(completeNum);
                        break;

                    case "4":
                        Console.Write("Enter task number to remove: ");
                        int removeNum = int.Parse(Console.ReadLine());
                        todo.RemoveTask(removeNum);
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}