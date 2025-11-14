using System.Windows;

namespace exambd
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadCustomers();
            LoadProducts();
            LoadOrders();
        }

        // Загрузка данных
        private void LoadCustomers()
        {
            var dbHelper = new DatabaseHelper();
            string query = "SELECT * FROM customers";
            var customers = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Email = reader.GetString(2),
                CreatedAt = reader.GetDateTime(3)
            });
            CustomersGrid.ItemsSource = customers;
        }

        private void LoadProducts()
        {
            var dbHelper = new DatabaseHelper();
            string query = "SELECT * FROM products";
            var products = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Price = reader.GetDecimal(2),
                Stock = reader.GetInt32(3)
            });
            ProductsGrid.ItemsSource = products;
        }

        private void LoadOrders()
        {
            var dbHelper = new DatabaseHelper();
            string query = @"SELECT orders.id, customers.name AS CustomerName, products.name AS ProductName, 
                                    orders.quantity, orders.order_date
                             FROM orders
                             JOIN customers ON orders.customer_id = customers.id
                             JOIN products ON orders.product_id = products.id";
            var orders = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                CustomerName = reader.GetString(1),
                ProductName = reader.GetString(2),
                Quantity = reader.GetInt32(3),
                OrderDate = reader.GetDateTime(4)
            });
            OrdersGrid.ItemsSource = orders;
        }

        // Обработчики для Products
        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var addProductWindow = new AddProductWindow();
            if (addProductWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is not null)
            {
                var selectedProduct = (dynamic)ProductsGrid.SelectedItem;
                var editProductWindow = new EditProductWindow(selectedProduct.Id, selectedProduct.Name, selectedProduct.Price, selectedProduct.Stock);
                if (editProductWindow.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
            else
            {
                MessageBox.Show("Please select a product to edit.");
            }
        }

        // Обработчики для Orders
        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var addOrderWindow = new AddOrderWindow();
            if (addOrderWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is not null)
            {
                var selectedOrder = (dynamic)OrdersGrid.SelectedItem;
                var editOrderWindow = new EditOrderWindow(selectedOrder.Id, selectedOrder.CustomerName, selectedOrder.ProductName, selectedOrder.Quantity);
                if (editOrderWindow.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
            else
            {
                MessageBox.Show("Please select an order to edit.");
            }
        }
        // Метод для кнопки "Add Customer"
        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            var addCustomerWindow = new AddCustomerWindow();
            if (addCustomerWindow.ShowDialog() == true)
            {
                // Логика обновления данных после добавления
                MessageBox.Show("Customer added successfully!");
            }
        }

        // Метод для кнопки "Edit Customer"
        private void EditCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (CustomersGrid.SelectedItem is not null)
            {
                var selectedCustomer = (dynamic)CustomersGrid.SelectedItem;
                var editCustomerWindow = new EditCustomerWindow(selectedCustomer.Id, selectedCustomer.Name, selectedCustomer.Email);
                if (editCustomerWindow.ShowDialog() == true)
                {
                    // Логика обновления данных после редактирования
                    MessageBox.Show("Customer updated successfully!");
                }
            }
            else
            {
                MessageBox.Show("Please select a customer to edit.");
            }
        }
    }
}
