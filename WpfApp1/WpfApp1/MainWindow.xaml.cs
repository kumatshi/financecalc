using System.Linq;
using System.Windows;
using WpfApp1.Models;


namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private WpfApp9Context _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new WpfApp9Context();

            LoadEmployees(); // Загружаем список сотрудников при старте программы
        }

        // Метод для загрузки сотрудников в DataGrid
        private void LoadEmployees()
        {
            var employees = _context.Employees.ToList();
            EmployeesDataGrid.ItemsSource = employees;
        }

        // Метод для обновления данных в таблице
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadEmployees(); // Обновляем список сотрудников
        }
    }
}
