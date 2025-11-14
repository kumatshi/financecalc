using System;
using System.Data.SQLite;
using System.Windows;

namespace ZhelenApp
{
    public partial class EditCustomerWindow : Window
    {
        private DatabaseHelper _databaseHelper = new DatabaseHelper();
        private Customer _customer;

        public EditCustomerWindow(Customer customer)
        {
            InitializeComponent();
            _customer = customer;
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            CustomerNameTextBox.Text = _customer.CustomerName;
            ContactPersonTextBox.Text = _customer.ContactPerson;
            PhoneNumberTextBox.Text = _customer.PhoneNumber;
            AddressTextBox.Text = _customer.Address;
        }

        private void SaveCustomerButton_Click(object sender, RoutedEventArgs e)
        {
            string customerName = CustomerNameTextBox.Text;
            string contactPerson = ContactPersonTextBox.Text;
            string phoneNumber = PhoneNumberTextBox.Text;
            string address = AddressTextBox.Text;

            string query = "UPDATE customers SET customer_name = @CustomerName, contact_person = @ContactPerson, phone_number = @PhoneNumber, address = @Address WHERE customer_id = @CustomerId";
            using (var connection = _databaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerName", customerName);
                    command.Parameters.AddWithValue("@ContactPerson", contactPerson);
                    command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@CustomerId", _customer.CustomerId);
                    command.ExecuteNonQuery();
                }
            }

            this.DialogResult = true; // Закрываем окно
        }
    }
}
