using System;
using System.Windows;

namespace exambd
{
    public partial class AddOrderWindow : Window
    {
        public AddOrderWindow()
        {
            InitializeComponent();
            LoadCustomers();
            LoadProducts();
        }

        private void LoadCustomers()
        {
            var dbHelper = new DatabaseHelper();
            string query = "SELECT id, name FROM customers";
            var customers = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
            CustomerComboBox.ItemsSource = customers;
            CustomerComboBox.DisplayMemberPath = "Name";
            CustomerComboBox.SelectedValuePath = "Id";
        }

        private void LoadProducts()
        {
            var dbHelper = new DatabaseHelper();
            string query = "SELECT id, name FROM products";
            var products = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
            ProductComboBox.ItemsSource = products;
            ProductComboBox.DisplayMemberPath = "Name";
            ProductComboBox.SelectedValuePath = "Id";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (CustomerComboBox.SelectedValue is null || ProductComboBox.SelectedValue is null)
            {
                MessageBox.Show("Please select a customer and a product.");
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text.Trim(), out var quantity) || quantity <= 0)
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            var dbHelper = new DatabaseHelper();
            string query = $@"
                INSERT INTO orders (customer_id, product_id, quantity) 
                VALUES ({CustomerComboBox.SelectedValue}, {ProductComboBox.SelectedValue}, {quantity})";
            dbHelper.ExecuteNonQuery(query);
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
