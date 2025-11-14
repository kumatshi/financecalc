using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace MovieTracker
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<MovieItem> Movies { get; set; } = new ObservableCollection<MovieItem>();

        private int nextId = 1;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void AddMovie_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(MovieTitleTextBox.Text))
            {
                Movies.Add(new MovieItem
                {
                    Id = nextId++,
                    Title = MovieTitleTextBox.Text,
                    IsCompleted = false
                });
                MovieTitleTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Movie/Show title cannot be empty.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RemoveWatched_Click(object sender, RoutedEventArgs e)
        {
            var watchedMovies = Movies.Where(m => m.IsCompleted).ToList();
            foreach (var movie in watchedMovies)
            {
                Movies.Remove(movie);
            }
        }
    }

    public class MovieItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
    }
}
