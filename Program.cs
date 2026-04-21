using System.Data;
using System.Text.Json;
using System.Text.Json.Nodes;
using static Task_Tracker.Tools;


namespace Task_Tracker
{
    class Start
    {
        public static void Main(string[] args)
        {
            // check if the JSON file exists first
            if (!File.Exists("Tasks.json"))
            {
                // Create the file and close the FileStream
                File.WriteAllText("Tasks.json", "[]");
            }

            // Handle empty call
            if(args.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must specify what action you want to happen.");
                Console.ResetColor();
                return;
            }

            if(args[0] == "add")
            {
                // command errors handling
                if (args.Length < 2)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You have to type in the name of the task.");
                    Console.ResetColor();
                    return;
                } 
                else if(args.Length > 2)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You provided more arguements than needed.\nSupposed Structure: add \"The name of your task\"");
                    Console.ResetColor();
                    return;
                }

                // adding a new task to the JSON file
                List<Task> TasksList = LoadTasksList();
                int nextID = TasksList.Count == 0 ? 1 : TasksList.Max(taskObject => taskObject.ID) + 1;
                Task newTask = new(nextID, args[1], DateTime.Now, DateTime.Now);
                TasksList.Add(newTask);
                SaveListToJson(TasksList);

                // signal process success
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Task added successfully!");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Task description: {newTask.Description}\nTask ID: {newTask.ID}");
                Console.ResetColor();
                return;
                
            } 

            else if(args[0] == "update")
            {
                string[] possibleOptionsToChange = ["status", "description"];
                string[] possibleStatus = ["todo", "in progress", "done"];

                // handle incomplete command
                if(args.Length < 4)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Command Incomplete.");
                    Console.ResetColor();
                    return;
                }

                List<Task> tasksList = LoadTasksList();

                // handle empty list of tasks
                if(tasksList.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Your todo list is empty.");
                    Console.ResetColor();
                    return;
                }
                // check if the ID is a digit
                if(!int.TryParse(args[1], out _))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Provided ID is invalid.");
                    Console.ResetColor();
                    return;
                }

                // handle wrong property changes
                if (!possibleOptionsToChange.Contains(args[2].ToLower()))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You only can update status or description of any task.");
                    Console.ResetColor();
                    return;
                }
                else if (string.Equals(args[2].ToLower(), "status") && !possibleStatus.Contains(args[3].ToLower()))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Typed status is invalid. Available statuses: todo, in progress, done.");
                    Console.ResetColor();
                    return;
                }

                // carry out the changes and store the success flag
                bool changeSucceeded = changeRequested(tasksList, args[1], args[2], args[3]);

                if (!changeSucceeded)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("The task that you requested doesn't exist.");
                    Console.ResetColor();
                    return;
                } 
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Task updated successfully.");
                    Console.ResetColor();
                    return;
                }

            }

            else if(args[0] == "delete")
            {
                // Command error handling
                if(args.Length > 2)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You have to provide the ID (or type 'all') of a task to be deleted.");
                    Console.ResetColor();
                    return;
                }
                else if(args.Length < 2)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("only type in the ID (or type 'all') of a task to be deleted.");
                    Console.ResetColor();
                    return;
                }

                List<Task> tasksList = LoadTasksList();

                if (int.TryParse(args[1], out _))
                {
                    bool foundItem = false;

                    // find the item's index to delete
                    int itemIndexToDelete = 0;
                    for(int i = 0; i < tasksList.Count; i++)
                    {
                        if(tasksList[i].ID == Convert.ToInt32(args[1]))
                        {
                            itemIndexToDelete = i;
                            foundItem = true;
                            break;
                        }
                    }

                    if (foundItem)
                    {
                        tasksList.RemoveAt(itemIndexToDelete);
                        SaveListToJson(tasksList);

                        // signal process success
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Task with ID {args[1]} has been deleted.");
                        Console.ResetColor();
                        return;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Task with ID {args[1]} does not exist.");
                        Console.ResetColor();
                        return;
                    }
                }
                else if (string.Equals(args[1], "all"))
                {
                    tasksList.Clear();
                    SaveListToJson(tasksList);

                    // signal clearing success
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("All tasks has been cleared.");
                    Console.ResetColor();
                    return;  
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid 'delete' command.");
                    Console.ResetColor();
                    return;
                }
            }

            else if(string.Equals(args[0], "list"))
            {
                // handle empty list case
                List<Task> tasksList = LoadTasksList();
                if(tasksList.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Your list is empty, nothing to show.");
                    Console.ResetColor();
                    return;
                }

                // find the longest description of task
                int longestDescription = 0;
                foreach (Task task in tasksList)
                {
                    if (task.Description.Length > longestDescription)
                    {
                        longestDescription = task.Description.Length;
                    }
                }

                // Ensure headers have enough room (at least 4 for "Task")
                int taskColWidth = Math.Max(longestDescription, 4) + 2;
                string format = "{0,-5} | {1,-" + taskColWidth + "} | {2,-15} | {3,-20} | {4,-20}";

                if(args.Length == 1)
                {
                    Console.WriteLine(format, "ID", "Task", "Status", "Created_at", "Updated_at");
                    Console.WriteLine(new string('-', 5 + 3 + taskColWidth + 3 + 15 + 3 + 20 + 3 + 20));
                    
                    foreach (Task task in tasksList)
                    {
                        Console.WriteLine(format, 
                            task.ID, 
                            task.Description, 
                            task.Status, 
                            task.Created_at.ToString("yyyy-MM-dd HH:mm"), 
                            task.Updated_at.ToString("yyyy-MM-dd HH:mm"));
                    }
                    Console.Write("\n");
                }

                else if(args.Length == 2 && new string[] {"todo", "in progress", "done"}.Contains(args[1]))
                {
                    // take out only the tasks with the specified filter (status)
                    List<Task> chosenTasks = [];
                    foreach(Task task in tasksList)
                    {
                        if(string.Equals(task.Status, args[1]))
                        {
                            chosenTasks.Add(task);
                        }
                    }

                    // printing out the chosen tasks
                    Console.WriteLine(format, "ID", "Task", "Status", "Created_at", "Updated_at");
                    Console.WriteLine(new string('-', 5 + 3 + taskColWidth + 3 + 15 + 3 + 20 + 3 + 20));

                    foreach(Task task in chosenTasks)
                    {
                        Console.WriteLine(format, 
                            task.ID, 
                            task.Description, 
                            task.Status, 
                            task.Created_at.ToString("yyyy-MM-dd HH:mm"), 
                            task.Updated_at.ToString("yyyy-MM-dd HH:mm"));
                    }
                    Console.Write("\n");
                }

                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid 'ls' command\nHow to use it: ls \"{status to filter tasks against}\"");
                    Console.ResetColor();
                    return;
                }
            }

            else 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Unknown command: {args[0]}");
                Console.ResetColor();
                return;
            }
        }
    }
}