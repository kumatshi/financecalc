using System.Collections.Generic;
using System.Windows;

namespace UserManagementApp
{
    public partial class MainWindow : Window
    {
        private DatabaseManager _databaseManager;

        public MainWindow()
        {
            InitializeComponent();
            _databaseManager = new DatabaseManager("users.db");
            _databaseManager.AddTestUser(); // Добавляем тестового пользователя
            LoadUsers();
        }
э
        private void LoadUsers()
        {
            var users = _databaseManager.GetUsers();
            UserDataGrid.ItemsSource = users;
        }
        public void Logout()
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
        private void MainWindow_Closed(object sender, System.EventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            // Получаем данные из текстовых полей
            string name = NameTextBox.Text;
            string position = PositionTextBox.Text;
            decimal salary;

            // Проверка на корректность ввода заработной платы
            if (!decimal.TryParse(SalaryTextBox.Text, out salary))
            {
                MessageBox.Show("Please enter a valid salary.");
                return;
            }

            string password = PasswordBox.Password; // Получаем пароль из PasswordBox

            // Создание нового пользователя
            var user = new User
            {
                Name = name,
                Position = position,
                Salary = salary,
                Password = password // Ввод пароля
            };
            _databaseManager.AddUser(user);
            LoadUsers();

            // Очистка полей ввода
            NameTextBox.Clear();
            PositionTextBox.Clear();
            SalaryTextBox.Clear();
            PasswordBox.Clear(); // Очищаем PasswordBox
        }

        private void UpdateUser_Click(object sender, RoutedEventArgs e)
        {
            if (UserDataGrid.SelectedItem is User selectedUser)
            {
                // Здесь вы можете реализовать диалог для редактирования пользователя
                selectedUser.Name = NameTextBox.Text; // Пример обновления
                selectedUser.Position = PositionTextBox.Text; // Пример обновления
                if (decimal.TryParse(SalaryTextBox.Text, out decimal newSalary))
                {
                    selectedUser.Salary = newSalary; // Обновление зарплаты
                }

                selectedUser.Password = PasswordBox.Password; // Обновление пароля
                _databaseManager.UpdateUser(selectedUser);
                LoadUsers();
            }
        }

        private void RemoveUser_Click(object sender, RoutedEventArgs e)
        {
            if (UserDataGrid.SelectedItem is User selectedUser)
            {
                _databaseManager.RemoveUser(selectedUser.Id);
                LoadUsers();
            }
        }
    }
}