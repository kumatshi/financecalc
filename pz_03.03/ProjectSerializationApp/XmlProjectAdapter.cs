using System;
using System.IO;
using System.Xml.Serialization;
using ProjectSerializationApp;

namespace ProjectSerializationApp
{
    public class XmlProjectAdapter : IProjectSerializer
    {
        public string Serialize(Project project)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Project));
            using StringWriter stringWriter = new StringWriter();
            xmlSerializer.Serialize(stringWriter, project);
            return stringWriter.ToString();
        }

        public Project Deserialize(string data)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Project));
            using StringReader stringReader = new StringReader(data);
            return (Project)xmlSerializer.Deserialize(stringReader);
        }
    }
}
