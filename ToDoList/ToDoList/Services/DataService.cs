using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ToDoList.Models;

namespace ToDoList.Services
{
    public class DataService
    {
        private readonly string _filePath;

        public DataService()
        {
            string appData = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
            _filePath = Path.Combine(appData, "ToDoList", "tasks.json");
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath));
        }

        public List<ToDoItem> LoadData()
        {
            if (!File.Exists(_filePath)) return new List<ToDoItem>();

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<ToDoItem>>(json) ?? new List<ToDoItem>();
            }
            catch
            {
                return new List<ToDoItem>();
            }
        }

        public void SaveData(List<ToDoItem> items)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(items, options);
            File.WriteAllText(_filePath, json);
        }
    }
}