using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Security.Cryptography;

namespace Strbeton_wpf_v0._1._2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ApplicationContext _context;

        public MainWindow()
        {
            InitializeComponent();
            RecreateDatabase();
            _context = new ApplicationContext();
            LoadData();
        }

        private void RecreateDatabase()
        {
            using (_context = new ApplicationContext())
            {
                _context.RecreateDatabase();
            }
        }

        private void LoadEmployees()
        {
            using (_context = new ApplicationContext())
            {
                var employees = _context.Employees
                    .Include(e => e.Position)
                    .Include(e => e.Auth)
                    .ToList();
                EmployeesDataGrid.ItemsSource = employees;
            }
        }

        private void LoadPositions()
        {
            using (_context = new ApplicationContext())
            {
                var positions = _context.Positions.ToList();
                PositionComboBox.ItemsSource = positions;
                PositionComboBox.DisplayMemberPath = "Name"; 
                PositionComboBox.SelectedValuePath = "Id";  
            }
        }
        private void LoadData(bool withHash = true)
        {
            var employees = _context.Employees
                .Select(e => new
                {
                    FullName = e.FullName,
                    PhoneNumber = e.PhoneNumber,
                    Position = e.Position,
                    Auth = new
                    {
                        Login = e.Auth.Login,
                        Password = withHash ? PasswordHasher.HashPassword(e.Auth.Password) : e.Auth.Password
                    }
                })
                .ToList();

            EmployeesDataGrid.ItemsSource = employees;
        }
        private void UpdateWithoutHash_Click(object sender, RoutedEventArgs e)
        {
            LoadData(withHash: false);
        }

        private void UpdateWithHash_Click(object sender, RoutedEventArgs e)
        {
            LoadData(withHash: true);
        }
        private void PositionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            using (_context = new ApplicationContext())
            {
                var selectedPositionId = (int?)PositionComboBox.SelectedValue;

                if (selectedPositionId.HasValue)
                {
                    var filteredEmployees = _context.Employees
                        .Include(e => e.Position)
                        .Include(e => e.Auth)
                        .Where(e => e.PositionId == selectedPositionId.Value)
                        .ToList();
                    EmployeesDataGrid.ItemsSource = filteredEmployees;
                }
                else
                {

                    LoadEmployees();
                }
            }
        }
    }
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            string salt = "nelli";  //ключ-слово для хеширования
            string saltedPassword = password + salt;

            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}