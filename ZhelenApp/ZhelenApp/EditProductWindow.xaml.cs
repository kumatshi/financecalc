using System;
using System.Data.SQLite;
using System.Windows;

namespace ZhelenApp
{
    public partial class EditProductWindow : Window
    {
        private DatabaseHelper _databaseHelper = new DatabaseHelper();
        private Product _product;

        public EditProductWindow(Product product)
        {
            InitializeComponent();
            _product = product;
            LoadProductData();
        }

        private void LoadProductData()
        {
            ProductNameTextBox.Text = _product.ProductName;
            CategoryTextBox.Text = _product.Category;
            PriceTextBox.Text = _product.PricePerUnit.ToString();
            QuantityTextBox.Text = _product.QuantityInStock.ToString();
        }

        private void SaveProductButton_Click(object sender, RoutedEventArgs e)
        {
            string productName = ProductNameTextBox.Text;
            string category = CategoryTextBox.Text;
            decimal price = decimal.Parse(PriceTextBox.Text);
            int quantity = int.Parse(QuantityTextBox.Text);

            string query = "UPDATE products SET product_name = @ProductName, category = @Category, price_per_unit = @Price, quantity_in_stock = @Quantity WHERE product_id = @ProductId";
            using (var connection = _databaseHelper.GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductName", productName);
                    command.Parameters.AddWithValue("@Category", category);
                    command.Parameters.AddWithValue("@Price", price);
                    command.Parameters.AddWithValue("@Quantity", quantity);
                    command.Parameters.AddWithValue("@ProductId", _product.ProductId);
                    command.ExecuteNonQuery();
                }
            }

            this.DialogResult = true; // Закрываем окно
        }
    }
}
