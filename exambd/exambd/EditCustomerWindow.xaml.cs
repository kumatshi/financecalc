using System.Windows;

namespace exambd
{
    public partial class EditCustomerWindow : Window
    {
        private readonly int customerId;

        public EditCustomerWindow(int id, string name, string email)
        {
            InitializeComponent();
            customerId = id;
            NameTextBox.Text = name;
            EmailTextBox.Text = email;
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
            string query = $"UPDATE customers SET name = '{name}', email = '{email}' WHERE id = {customerId}";
            dbHelper.ExecuteNonQuery(query);

            DialogResult = true; // Закрываем окно и сигнализируем об успехе
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false; // Закрываем окно без изменений
        }
    }
}
