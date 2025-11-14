using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.Data.SQLite;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Security.Cryptography;
using System.Text;
using System.Data;

namespace ZhelenApp
{
    public partial class MainWindow : Window
    {
        private DatabaseHelper databaseHelper = new DatabaseHelper();

        public MainWindow()
        {
            InitializeComponent();
            Dispatcher.BeginInvoke(new Action(() =>
            {
                LoadProducts();
                LoadCustomers();
                LoadOrders();
                
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private PermissionManager _permissionManager;

        public MainWindow(PermissionManager permissionManager)
        {
            InitializeComponent();
            _permissionManager = permissionManager;

           
            ConfigureUI();
        }

        private void ConfigureUI()
        {
            AddProductButton.IsEnabled = _permissionManager.CanExecute("ADD");
            EditProductButton.IsEnabled = _permissionManager.CanExecute("UPDATE");
            DeleteProductButton.IsEnabled = _permissionManager.CanExecute("DELETE");
        }



        #region Продукты

        public void LoadProducts()
        {
            var products = databaseHelper.ExecuteQuery<Product>(
                "SELECT * FROM products", // SQL-запрос
                reader => new Product     // Лямбда-функция для маппинга данных
                {
                    ProductId = Convert.ToInt32(reader["product_id"]),
                    ProductName = reader["product_name"].ToString(),
                    Category = reader["category"].ToString(),
                    PricePerUnit = Convert.ToDecimal(reader["price_per_unit"]),
                    QuantityInStock = Convert.ToInt32(reader["quantity_in_stock"])
                }
            );

            // Теперь данные загружены, и мы можем привязать их к DataGrid
            ProductsDataGrid.ItemsSource = products;
        }

        
        
        






        private void AddProduct(object sender, RoutedEventArgs e)
        {
            var addProductWindow = new AddProductWindow();
            if (addProductWindow.ShowDialog() == true)
            {
                LoadProducts();  // Перезагружаем список продуктов
            }
        }

        private void EditProduct(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                var editProductWindow = new EditProductWindow(selectedProduct);
                if (editProductWindow.ShowDialog() == true)
                {
                    LoadProducts();  // Перезагружаем список продуктов
                }
            }
        }

        private void DeleteProduct(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                string query = "DELETE FROM products WHERE product_id = @ProductId";
                using (var connection = databaseHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductId", selectedProduct.ProductId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadProducts();  // Перезагружаем список продуктов
            }
        }

        private void ExportProductsToPDF(object sender, RoutedEventArgs e)
        {
            var pdfReportGenerator = new PdfReportGenerator(databaseHelper);
            pdfReportGenerator.ExportToPDF("products");

        }

        #endregion

        #region Клиенты

        private void LoadCustomers()
        {
            var customers = databaseHelper.ExecuteQuery<Customer>(
                "SELECT * FROM customers",
                reader => new Customer
                {
                    CustomerId = Convert.ToInt32(reader["customer_id"]),
                    CustomerName = reader["customer_name"].ToString(),
                    ContactPerson = reader["contact_person"].ToString(),
                    PhoneNumber = reader["phone_number"].ToString(),
                    Address = reader["address"].ToString()
                }
            );

            CustomersDataGrid.ItemsSource = customers;
        }

        

        private void AddCustomer(object sender, RoutedEventArgs e)
        {
            var addCustomerWindow = new AddCustomerWindow();
            if (addCustomerWindow.ShowDialog() == true)
            {
                LoadCustomers();  // Перезагружаем список клиентов
            }
        }

        private void EditCustomer(object sender, RoutedEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customer selectedCustomer)
            {
                var editCustomerWindow = new EditCustomerWindow(selectedCustomer);
                if (editCustomerWindow.ShowDialog() == true)
                {
                    LoadCustomers();  // Перезагружаем список клиентов
                }
            }
        }

        private void DeleteCustomer(object sender, RoutedEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customer selectedCustomer)
            {
                string query = "DELETE FROM customers WHERE customer_id = @CustomerId";
                using (var connection = databaseHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CustomerId", selectedCustomer.CustomerId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadCustomers();  // Перезагружаем список клиентов
            }
        }

        private void ExportCustomersToPDF(object sender, RoutedEventArgs e)
        {
            var pdfReportGenerator = new PdfReportGenerator(databaseHelper);
            pdfReportGenerator.ExportToPDF("customers");

        }

        #endregion

        #region Заказы

        private void LoadOrders()
        {
            var orders = databaseHelper.ExecuteQuery<Order>(
                "SELECT * FROM orders",
                reader => new Order
                {
                    OrderId = Convert.ToInt32(reader["order_id"]),
                    CustomerId = Convert.ToInt32(reader["customer_id"]),
                    OrderDate = Convert.ToDateTime(reader["order_date"]),
                    DeliveryDate = reader["delivery_date"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(reader["delivery_date"]),
                    TotalPrice = Convert.ToDecimal(reader["total_price"])
                }
            );

            OrdersDataGrid.ItemsSource = orders;
        }

        private void ResetOrderFilter(object sender, RoutedEventArgs e)
        {
            OrderFilter.Text = string.Empty;
            LoadOrders();
        }

        private void AddOrder(object sender, RoutedEventArgs e)
        {
            var addOrderWindow = new AddOrderWindow();
            if (addOrderWindow.ShowDialog() == true)
            {
                LoadOrders();  // Перезагружаем список заказов
            }
        }

        private void EditOrder(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                var editOrderWindow = new EditOrderWindow(selectedOrder);
                if (editOrderWindow.ShowDialog() == true)
                {
                    LoadOrders();  // Перезагружаем список заказов
                }
            }
        }

        private void DeleteOrder(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                string query = "DELETE FROM orders WHERE order_id = @OrderId";
                using (var connection = databaseHelper.GetConnection())
                {
                    connection.Open();
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", selectedOrder.OrderId);
                        command.ExecuteNonQuery();
                    }
                }

                LoadOrders();  // Перезагружаем список заказов
            }
        }

        private void ExportOrdersToPDF(object sender, RoutedEventArgs e)
        {
            var pdfReportGenerator = new PdfReportGenerator(databaseHelper);
            pdfReportGenerator.ExportToPDF("products");
        }

        #endregion
    }
    

}
