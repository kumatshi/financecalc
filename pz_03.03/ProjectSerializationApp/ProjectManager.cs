using System;
using System.Collections.Generic;
using ProjectSerializationApp;

namespace ProjectSerializationApp
{
    public class ProjectManager
    {
        private List<Project> _projects = new List<Project>();

        public void AddProject(Project project)
        {
            _projects.Add(project);
        }

        public List<Project> GetProjects() => _projects;
    }
}
