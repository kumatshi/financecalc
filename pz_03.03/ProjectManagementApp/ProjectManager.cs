using System.Collections.Generic;
using ProjectManagementApp;

namespace ProjectManagementApp
{
    public class ProjectManager
    {
        private List<Project> _projects = new List<Project>();
        private TaskManager _taskManager = new TaskManager();

        public void CreateProject(string projectName)
        {
            _projects.Add(new Project(projectName));
        }

        public void AddTaskToProject(string projectName, string taskName)
        {
            var project = _projects.Find(p => p.Name == projectName);
            if (project != null)
            {
                var task = new Task(taskName);
                project.AddTask(task);
                _taskManager.AddTask(task);
            }
        }

        public List<Project> GetProjects() => _projects;

        public List<Task> GetTasks() => _taskManager.GetTasks();
    }
}
