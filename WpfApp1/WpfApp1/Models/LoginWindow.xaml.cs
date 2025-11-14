using System.Linq;
using System.Windows;
using WpfApp1.Helpers;
using WpfApp1.Models;
using WpfApp1;


namespace WpfApp1
{
    public partial class LoginWindow : Window
    {
        private readonly WpfApp9Context _context;

        public LoginWindow()
        {
            InitializeComponent();
            _context = new WpfApp9Context();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text;  // Поле для ввода логина
            var password = PasswordTextBox.Password; // Поле для ввода пароля (из PasswordBox)

            if (!string.IsNullOrEmpty(login) && !string.IsNullOrEmpty(password))
            {
                var passwordHash = PasswordHelper.HashPassword(password);

                var employee = _context.Employees
                    .FirstOrDefault(e => e.Login == login && e.PasswordHash == passwordHash);

                if (employee != null)
                {
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close(); // Закрываем LoginWindow после успешной авторизации
                }
                else
                {
                    MessageBox.Show("Неправильный логин или пароль.");
                }
            }
            else
            {
                MessageBox.Show("Введите логин и пароль.");
            }
        }
    }
}
