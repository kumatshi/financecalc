using System;
using System.Data.SQLite;
using System.Windows;

namespace ZhelenApp
{
    public partial class EditOrderWindow : Window
    {
        private DatabaseHelper _databaseHelper = new DatabaseHelper();
        private Order _order;

        public EditOrderWindow(Order order)
        {
            InitializeComponent();
            _order = order;
            LoadOrderData();
            LoadCustomers();
        }

        private void LoadOrderData()
        {
            CustomerComboBox.SelectedValue = _order.CustomerId;
            OrderDatePicker.SelectedDate = _order.OrderDate;
            DeliveryDatePicker.SelectedDate = _order.DeliveryDate;
            TotalPriceTextBox.Text = _order.TotalPrice.ToString();
        }

        private void LoadCustomers()
        {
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

        private void SaveOrderButton_Click(object sender, RoutedEventArgs e)
        {
            int customerId = (int)CustomerComboBox.SelectedValue;
            DateTime orderDate = OrderDatePicker.SelectedDate.Value;
            DateTime? deliveryDate = DeliveryDatePicker.SelectedDate;
            decimal totalPrice = decimal.Parse(TotalPriceTextBox.Text);

            string query = "UPDATE orders SET customer_id = @CustomerId, order_date = @OrderDate, delivery_date = @DeliveryDate, total_price = @TotalPrice WHERE order_id = @OrderId";
            using (var connection = _databaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    command.Parameters.AddWithValue("@OrderDate", orderDate);
                    command.Parameters.AddWithValue("@DeliveryDate", (object)deliveryDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@TotalPrice", totalPrice);
                    command.Parameters.AddWithValue("@OrderId", _order.OrderId);
                    command.ExecuteNonQuery();
                }
            }

            this.DialogResult = true; // Закрываем окно после сохранения
        }
    }
}
