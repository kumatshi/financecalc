using System.Collections.Generic;
using System.Windows;

namespace Gazprom.Views
{
    public partial class ProductsWindow : Window
    {
        public ProductsWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            
            var products = new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Газовый баллон", ProductPrice = 500, ProductStock = 120 },
                new Product { ProductID = 2, ProductName = "Бензин", ProductPrice = 100, ProductStock = 200 }
            };
            ProductsDataGrid.ItemsSource = products;
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления в разработке.", "Добавить товар");
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция редактирования в разработке.", "Редактировать товар");
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция удаления в разработке.", "Удалить товар");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public int ProductStock { get; set; }
    }
}
