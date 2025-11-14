using System;
using ProjectSerializationApp; 
using ProjectSerializationApp;
namespace ProjectSerializationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Project project = new Project("Разработка ПО", "Создание CRM-системы", DateTime.Now.AddMonths(3));
            project.Tasks.Add("Анализ требований");
            project.Tasks.Add("Разработка интерфейса");
            project.Tasks.Add("Бэкенд-разработка");

            
            IProjectSerializer jsonAdapter = new JsonProjectAdapter();
            string jsonData = jsonAdapter.Serialize(project);
            Console.WriteLine(" JSON формат:");
            Console.WriteLine(jsonData);

            
            Project projectFromJson = jsonAdapter.Deserialize(jsonData);
            Console.WriteLine($" Проект восстановлен из JSON: {projectFromJson.Name}");

            
            IProjectSerializer xmlAdapter = new XmlProjectAdapter();
            string xmlData = xmlAdapter.Serialize(project);
            Console.WriteLine("\n XML формат:");
            Console.WriteLine(xmlData);

            // Десериализация XML
            Project projectFromXml = xmlAdapter.Deserialize(xmlData);
            Console.WriteLine($" Проект восстановлен из XML: {projectFromXml.Name}");
        }
    }
}
