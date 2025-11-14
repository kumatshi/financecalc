using System.Windows;
using System.Windows.Controls;

namespace WpfEFApp
{
    public partial class AddProductWindow : Window
    {
        private ZhelenDatabaseEntities _context;

        public AddProductWindow(ZhelenDatabaseEntities context)
        {
            InitializeComponent();
            _context = context;
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var product = new products
            {
                product_name = ProductNameTextBox.Text,
                category = CategoryTextBox.Text,
                price_per_unit = decimal.Parse(PriceTextBox.Text),
                quantity_in_stock = 0 // Задайте значение по умолчанию
            };

            _context.products.Add(product);
            _context.SaveChanges();
            MessageBox.Show("Продукт добавлен!");
            Close();
        }
    }
}
