using System.Windows;
using System.Windows.Controls;

namespace exambd
{
    public partial class EditProductWindow : Window
    {
        private readonly int productId;

        public EditProductWindow(int id, string name, decimal price, int stock)
        {
            InitializeComponent();
            productId = id;
            NameTextBox.Text = name;
            PriceTextBox.Text = price.ToString();
            StockTextBox.Text = stock.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            if (!decimal.TryParse(PriceTextBox.Text.Trim(), out var price) || price <= 0)
            {
                MessageBox.Show("Invalid price.");
                return;
            }
            if (!int.TryParse(StockTextBox.Text.Trim(), out var stock) || stock < 0)
            {
                MessageBox.Show("Invalid stock quantity.");
                return;
            }

            var dbHelper = new DatabaseHelper();
            string query = $"UPDATE products SET name = '{name}', price = {price}, stock = {stock} WHERE id = {productId}";
            dbHelper.ExecuteNonQuery(query);
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
