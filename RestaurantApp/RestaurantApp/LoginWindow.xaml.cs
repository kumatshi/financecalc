using System;
using System.Windows;
using System.Linq;
using RestaurantApp;

namespace RestaurantApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            using (var context = new RestaurantContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Username == username);
                if (user != null && PasswordHelper.HashPassword(password) == user.PasswordHash)
                {
                    var mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    ErrorMessage.Text = "Invalid username or password.";
                }
            }
        }


    }
}
