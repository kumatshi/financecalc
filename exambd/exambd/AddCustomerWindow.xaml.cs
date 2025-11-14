using System.Windows;

namespace exambd
{
    public partial class AddCustomerWindow : Window
    {
        public AddCustomerWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Name and Email cannot be empty.");
                return;
            }

            var dbHelper = new DatabaseHelper();
            string query = $"INSERT INTO customers (name, email) VALUES ('{name}', '{email}')";
            dbHelper.ExecuteNonQuery(query);

            DialogResult = true; // Закрываем окно и сигнализируем об успехе
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false; // Закрываем окно без изменений
        }
    }
}
