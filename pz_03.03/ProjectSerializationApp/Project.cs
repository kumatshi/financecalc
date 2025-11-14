using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace ProjectSerializationApp
{
    [XmlRoot("Project")] 
    public class Project
    {
        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("Deadline")]
        public DateTime Deadline { get; set; }

        [XmlArray("Tasks")]
        [XmlArrayItem("Task")]
        public List<string> Tasks { get; set; }

        
        public Project()
        {
            Tasks = new List<string>();
        }

        public Project(string name, string description, DateTime deadline)
        {
            Name = name;
            Description = description;
            Deadline = deadline;
            Tasks = new List<string>();
        }
    }
}
