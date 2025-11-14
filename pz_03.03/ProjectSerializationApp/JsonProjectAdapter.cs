using System;
using System.Text.Json;
using ProjectSerializationApp;

namespace ProjectSerializationApp
{
    public class JsonProjectAdapter : IProjectSerializer
    {
        public string Serialize(Project project)
        {
            return JsonSerializer.Serialize(project, new JsonSerializerOptions { WriteIndented = true });
        }

        public Project Deserialize(string data)
        {
            return JsonSerializer.Deserialize<Project>(data);
        }
    }
}
