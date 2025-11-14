using System.Windows;

namespace UserManagementApp
{
    public partial class LoginWindow : Window
    {
        private DatabaseManager _databaseManager;

        public LoginWindow()
        {
            InitializeComponent();
            _databaseManager = new DatabaseManager("users.db");
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (ValidateUser(username, password))
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }

        private bool ValidateUser(string username, string password)
        {
            var users = _databaseManager.GetUsers();
            foreach (var user in users)
            {
                if (user.Name == username && VerifyPassword(user.Password, password))
                {
                    return true;
                }
            }
            return false;
        }

        private bool VerifyPassword(string storedHash, string password)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2) return false;

            var salt = Convert.FromBase64String(parts[0]);
            var hash = parts[1];

            using (var hmac = new System.Security.Cryptography.HMACSHA256(salt))
            {
                var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(computedHash) == hash;
            }
        }
    }
}