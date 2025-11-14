using System.Windows;
using System.Windows.Controls;

namespace CaptchaApp
{
    public partial class MainWindow : Window
    {
        private int failedAttempts = 0; // Счетчик неудачных попыток

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Простая проверка логина и пароля
            if (UsernameTextBox.Text == "admin" && PasswordBox.Password == "password")
            {
                MessageBox.Show("Login successful!");
                failedAttempts = 0; // Сброс счетчика после успешного входа
            }
            else
            {
                failedAttempts++;
                MessageBox.Show("Incorrect username or password.");

                if (failedAttempts >= 3)
                {
                    // Показ капчи после трех неудачных попыток
                    CaptchaWindow captchaWindow = new CaptchaWindow();
                    if (captchaWindow.ShowDialog() == true)
                    {
                        MessageBox.Show("Captcha verified successfully.");
                        failedAttempts = 0; // Сброс счетчика после успешного ввода капчи
                    }
                    else
                    {
                        MessageBox.Show("Captcha verification failed. Try again.");
                    }
                }
            }
        }
    }
}