using System.Windows;
using System.Windows.Controls;

namespace exambd
{
    public partial class AddProductWindow : Window
    {
        public AddProductWindow()
        {
            InitializeComponent();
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
            string query = $"INSERT INTO products (name, price, stock) VALUES ('{name}', {price}, {stock})";
            dbHelper.ExecuteNonQuery(query);
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
