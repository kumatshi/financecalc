namespace ProjectManagementApp
{
    public class Task
    {
        public string Name { get; set; }
        public TaskStatus Status { get; set; }

        public Task(string name)
        {
            Name = name;
            Status = TaskStatus.NotStarted;
        }

        public void Start()
        {
            Status = TaskStatus.InProgress;
        }

        public void Complete()
        {
            Status = TaskStatus.Completed;
        }

        public override string ToString()
        {
            return $"{Name} - {Status}";
        }
    }
}
