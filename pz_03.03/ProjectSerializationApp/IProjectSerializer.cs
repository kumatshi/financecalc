using ProjectSerializationApp;

namespace ProjectSerializationApp
{
    public interface IProjectSerializer
    {
        string Serialize(Project project);
        Project Deserialize(string data);
    }
}
