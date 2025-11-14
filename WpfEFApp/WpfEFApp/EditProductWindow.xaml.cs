using System.Windows;
using System.Windows.Controls;

namespace WpfEFApp
{
    public partial class EditProductWindow : Window
    {
        private ZhelenDatabaseEntities _context;
        private products _product;

        public EditProductWindow(ZhelenDatabaseEntities context, products product)
        {
            InitializeComponent();
            _context = context;
            _product = product;

            ProductNameTextBox.Text = _product.product_name;
            CategoryTextBox.Text = _product.category;
            PriceTextBox.Text = _product.price_per_unit.ToString();
        }

        private void SaveProductButton_Click(object sender, RoutedEventArgs e)
        {
            _product.product_name = ProductNameTextBox.Text;
            _product.category = CategoryTextBox.Text;
            _product.price_per_unit = decimal.Parse(PriceTextBox.Text);

            _context.SaveChanges();
            MessageBox.Show("Продукт обновлён!");
            Close();
        }
    }
}
