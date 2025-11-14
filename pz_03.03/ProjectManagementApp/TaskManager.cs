using System.Collections.Generic;
using System.Linq;

namespace ProjectManagementApp
{
    public class TaskManager
    {
        private List<Task> _tasks = new List<Task>();

        public void AddTask(Task task)
        {
            _tasks.Add(task);
        }

        public List<Task> GetTasks() => _tasks;

        public Task GetTaskByName(string name)
        {
            return _tasks.FirstOrDefault(t => t.Name == name);
        }
    }
}
