using System;
using ProjectManagementApp;
using ProjectManagementApp;

namespace ProjectManagementApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ProjectManager projectManager = new ProjectManager();

            
            projectManager.CreateProject("Разработка приложения");

            
            projectManager.AddTaskToProject("Разработка приложения", "Разработка интерфейса");
            projectManager.AddTaskToProject("Разработка приложения", "Реализация базы данных");

           
            Console.WriteLine(" Проекты:");
            foreach (var project in projectManager.GetProjects())
            {
                Console.WriteLine(project);
            }

            
            Console.WriteLine("\n Задачи:");
            foreach (var task in projectManager.GetTasks())
            {
                Console.WriteLine(task);
            }
        }
    }
}
