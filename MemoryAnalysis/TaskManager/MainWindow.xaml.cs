using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace TaskManager
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<TaskItem> Tasks { get; set; } = new ObservableCollection<TaskItem>();

        private int nextId = 1;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskTitleTextBox.Text))
            {
                Tasks.Add(new TaskItem
                {
                    Id = nextId++,
                    Title = TaskTitleTextBox.Text,
                    IsCompleted = false
                });
                TaskTitleTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Task title cannot be empty.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RemoveTask_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListView.SelectedItem is TaskItem selectedTask)
            {
                Tasks.Remove(selectedTask);
            }
            else
            {
                MessageBox.Show("Please select a task to remove.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
    }
}
