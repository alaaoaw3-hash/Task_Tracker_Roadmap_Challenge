using System.Text.Json;

namespace Task_Tracker
{
    public class Task(int id, string description, DateTime created_at, DateTime updated_at, string status = "todo")
    {
        public int ID { get; set; } = id;
        public string Description { get; set; } = description;
        public DateTime Created_at { get; set; } = created_at;
        public DateTime Updated_at { get; set; } = updated_at;
        public string Status { get; set; } = status;
    }

    public class Tools
    {
        public static List<Task> LoadTasksList()
        {
            string filePath = "Tasks.json";
            if(!File.Exists(filePath)) return [];

            string jsonFileString = File.ReadAllText(filePath);
            if(string.IsNullOrWhiteSpace(jsonFileString)) return [];

            return JsonSerializer.Deserialize<List<Task>>(jsonFileString) ?? [];
        }

        public static void SaveListToJson(List<Task> tasks)
        {
            string listSerialized = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText("Tasks.json", listSerialized);
        }

        public static bool changeRequested(List<Task> tasksList, string second_arg, string third_arg, string fourth_arg)
        {
            foreach(Task task in tasksList)
                {
                    if(task.ID == Convert.ToInt32(second_arg))
                    {
                        switch (third_arg.ToLower())
                        {
                            case "status":
                                task.Status = fourth_arg;
                                task.Updated_at = DateTime.Now;
                                break;
                            case "description":
                                task.Description = fourth_arg;
                                task.Updated_at = DateTime.Now;
                                break;    
                        }
                        SaveListToJson(tasksList);
                        return true;
                    }
                }
                return false;
        }
    }
}