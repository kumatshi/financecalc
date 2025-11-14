using System.Collections.Generic;

namespace ProjectManagementApp
{
    public class Project
    {
        public string Name { get; set; }
        public List<Task> Tasks { get; set; }

        public Project(string name)
        {
            Name = name;
            Tasks = new List<Task>();
        }

        public void AddTask(Task task)
        {
            Tasks.Add(task);
        }

        public override string ToString()
        {
            return $"{Name} ({Tasks.Count} задач)";
        }
    }
}
