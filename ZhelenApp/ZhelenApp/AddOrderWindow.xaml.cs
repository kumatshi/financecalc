using System;
using System.Data.SQLite;
using System.Windows;

namespace ZhelenApp
{
    public partial class AddOrderWindow : Window
    {
        private DatabaseHelper _databaseHelper = new DatabaseHelper();

        public AddOrderWindow()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            // Загружаем клиентов в ComboBox
            var customers = _databaseHelper.ExecuteQuery<Customer>(
                "SELECT * FROM customers",
                reader => new Customer
                {
                    CustomerId = Convert.ToInt32(reader["customer_id"]),
                    CustomerName = reader["customer_name"].ToString()
                }
            );
            CustomerComboBox.ItemsSource = customers;
            CustomerComboBox.DisplayMemberPath = "CustomerName";
            CustomerComboBox.SelectedValuePath = "CustomerId";
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            int customerId = (int)CustomerComboBox.SelectedValue;
            DateTime orderDate = OrderDatePicker.SelectedDate.Value;
            DateTime? deliveryDate = DeliveryDatePicker.SelectedDate;
            decimal totalPrice = decimal.Parse(TotalPriceTextBox.Text);

            string query = "INSERT INTO orders (customer_id, order_date, delivery_date, total_price) VALUES (@CustomerId, @OrderDate, @DeliveryDate, @TotalPrice)";
            using (var connection = _databaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    command.Parameters.AddWithValue("@OrderDate", orderDate);
                    command.Parameters.AddWithValue("@DeliveryDate", (object)deliveryDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@TotalPrice", totalPrice);
                    command.ExecuteNonQuery();
                }
            }

            this.DialogResult = true; // Закрываем окно после добавления
        }
    }
}
