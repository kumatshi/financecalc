using System.Windows;

namespace exambd
{
    public partial class EditOrderWindow : Window
    {
        private readonly int orderId;

        public EditOrderWindow(int id, int customerId, int productId, int quantity)
        {
            InitializeComponent();
            orderId = id;
            LoadCustomers(customerId);
            LoadProducts(productId);
            QuantityTextBox.Text = quantity.ToString();
        }

        private void LoadCustomers(int selectedCustomerId)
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
            CustomerComboBox.SelectedValue = selectedCustomerId;
        }

        private void LoadProducts(int selectedProductId)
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
            ProductComboBox.SelectedValue = selectedProductId;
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
                UPDATE orders 
                SET customer_id = {CustomerComboBox.SelectedValue}, 
                    product_id = {ProductComboBox.SelectedValue}, 
                    quantity = {quantity} 
                WHERE id = {orderId}";
            dbHelper.ExecuteNonQuery(query);
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
