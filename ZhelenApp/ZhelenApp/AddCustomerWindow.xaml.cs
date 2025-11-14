using System;
using System.Data.SQLite;
using System.Windows;

namespace ZhelenApp
{
    public partial class AddCustomerWindow : Window
    {
        private DatabaseHelper _databaseHelper = new DatabaseHelper();

        public AddCustomerWindow()
        {
            InitializeComponent();
        }

        private void AddCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            string customerName = CustomerNameTextBox.Text;
            string contactPerson = ContactPersonTextBox.Text;
            string phoneNumber = PhoneNumberTextBox.Text;
            string address = AddressTextBox.Text;

            string query = "INSERT INTO customers (customer_name, contact_person, phone_number, address) VALUES (@CustomerName, @ContactPerson, @PhoneNumber, @Address)";
            using (var connection = _databaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerName", customerName);
                    command.Parameters.AddWithValue("@ContactPerson", contactPerson);
                    command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    command.Parameters.AddWithValue("@Address", address);
                    command.ExecuteNonQuery();
                }
            }

            this.DialogResult = true; // Закрываем окно
        }
    }
}
