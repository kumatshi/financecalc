using System.Windows;
using System.Windows.Controls;
using RestaurantApp;
using static RestaurantApp.MainWindow;

namespace RestaurantApp
{
    public partial class AddUserWindow : Window
    {
        public AddUserWindow()
        {
            InitializeComponent();
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();
            string role = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                ResultMessage.Text = "All fields are required.";
                return;
            }

            string result = UserService.AddUser(username, password, role);
            ResultMessage.Text = result;
        }
    }
}
