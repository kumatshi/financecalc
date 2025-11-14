using System.Data.SQLite;
using System.Linq;
using System.Windows;

namespace ZhelenApp
{
    public partial class LoginWindow : Window
    {
        private DatabaseHelper databaseHelper = new DatabaseHelper();

        public LoginWindow()
        {
            InitializeComponent();
        }

       
        private void OnLoginButtonClick(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            var query = "SELECT user_id, role FROM users WHERE username = @Username AND password = @Password";
            using (var connection = new DatabaseHelper().GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = Convert.ToInt32(reader["user_id"]);
                            string role = reader["role"].ToString();

                            
                            var permissionManager = new PermissionManager();
                            permissionManager.LoadPermissions(userId);

                           
                            var mainWindow = new MainWindow(permissionManager);
                            mainWindow.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неправильное имя пользователя или пароль.");
                        }
                    }
                }
            }
        }

        // Обработчик для кнопки "Создать пользователя"
        private void OnCreateUserButtonClick(object sender, RoutedEventArgs e)
        {
            // Окно для создания нового пользователя
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите имя пользователя и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Добавление нового пользователя в базу данных
            AddUser(username, password);

            MessageBox.Show("Пользователь создан. Вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Метод для добавления пользователя в базу данных
        private void AddUser(string username, string password)
        {
            string query = "INSERT INTO users (username, password) VALUES (@username, @password)";
            using (var connection = databaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password); // В реальной ситуации, используйте хеширование пароля
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
