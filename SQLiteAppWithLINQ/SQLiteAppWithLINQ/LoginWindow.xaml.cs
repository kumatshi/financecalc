using System;
using System.Data.SQLite;
using System.Windows;

namespace SQLiteAppWithLINQ
{
    public partial class LoginWindow : Window
    {
        private readonly DatabaseHelper _databaseHelper;

        public LoginWindow()
        {
            InitializeComponent();
            _databaseHelper = new DatabaseHelper();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";
            var parameters = new System.Data.SQLite.SQLiteParameter[]
            {
                new System.Data.SQLite.SQLiteParameter("@Username", username),
                new System.Data.SQLite.SQLiteParameter("@Password", password)
            };

            int userExists = _databaseHelper.ExecuteScalar(query, parameters);
            if (userExists > 0)
            {
                new MainWindow().Show();
                Close();
            }
            else
            {
                ErrorMessage.Text = "Неверное имя пользователя или пароль.";
            }
        }
    }
}
