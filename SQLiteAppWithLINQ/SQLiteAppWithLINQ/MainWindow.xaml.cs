using System;
using System.Collections.Generic;
using System.Windows;
using System.Data.SQLite;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.Windows.Controls;

namespace SQLiteAppWithLINQ
{
    public partial class MainWindow : Window
    {
        private readonly DatabaseHelper _databaseHelper;

        public MainWindow()
        {
            InitializeComponent();
            _databaseHelper = new DatabaseHelper();
            LoadData();
        }

        // Загрузка данных в таблицу
        private void LoadData()
        {
            try
            {
                string query = "SELECT * FROM Products";
                var products = _databaseHelper.ExecuteQuery(query, reader => new Product
                {
                    Id = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    Category = reader.GetString(2),
                    PricePerUnit = reader.GetDecimal(3),
                    QuantityInStock = reader.GetInt32(4)
                }) ?? new List<Product>();

                ProductsDataGrid.ItemsSource = products;
            }
            catch (NullReferenceException ex)
            {
                MessageBox.Show($"Ошибка (NullReferenceException): {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }


        // Добавление нового продукта
        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string query = "INSERT INTO Products (ProductName, Category, PricePerUnit, QuantityInStock) " +
                               "VALUES ('Новый продукт', 'Категория', 100.00, 50)";
                _databaseHelper.ExecuteNonQuery(query);

                LoadData();
                MessageBox.Show("Продукт успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления продукта: {ex.Message}");
            }
        }

        // Обновление выбранного продукта
        private void UpdateProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ProductsDataGrid.SelectedItem is Product selectedProduct)
                {
                    string query = $"UPDATE Products SET ProductName = 'Обновленное название', PricePerUnit = 200.00 " +
                                   $"WHERE Id = {selectedProduct.Id}";
                    _databaseHelper.ExecuteNonQuery(query);

                    LoadData();
                    MessageBox.Show("Продукт успешно обновлен!");
                }
                else
                {
                    MessageBox.Show("Выберите продукт для обновления.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления продукта: {ex.Message}");
            }
        }

        // Удаление выбранного продукта
        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ProductsDataGrid.SelectedItem is Product selectedProduct)
                {
                    string query = $"DELETE FROM Products WHERE Id = {selectedProduct.Id}";
                    _databaseHelper.ExecuteNonQuery(query);

                    LoadData();
                    MessageBox.Show("Продукт успешно удален!");
                }
                else
                {
                    MessageBox.Show("Выберите продукт для удаления.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления продукта: {ex.Message}");
            }
        }

        // Пример LINQ-запроса
        private void LinqQueryButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Пример запроса для продуктов по категории
                string queryCategory = "SELECT * FROM Products WHERE Category = 'Пельмени'";
                var categoryProducts = _databaseHelper.ExecuteQuery(queryCategory, reader => new Product
                {
                    Id = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    Category = reader.GetString(2),
                    PricePerUnit = reader.GetDecimal(3),
                    QuantityInStock = reader.GetInt32(4)
                });
                CategoryProductsDataGrid.ItemsSource = categoryProducts;

                // Пример запроса для продуктов с ценой от 300 до 450
                string queryPrice = "SELECT * FROM Products WHERE PricePerUnit BETWEEN 300 AND 450";
                var priceRangeProducts = _databaseHelper.ExecuteQuery(queryPrice, reader => new Product
                {
                    Id = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    Category = reader.GetString(2),
                    PricePerUnit = reader.GetDecimal(3),
                    QuantityInStock = reader.GetInt32(4)
                });
                PriceRangeProductsDataGrid.ItemsSource = priceRangeProducts;

                MessageBox.Show("Запрос выполнен успешно.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса: {ex.Message}");
            }
        }

        // Фильтрация данных
        private void FilterData(object sender, RoutedEventArgs e)
        {
            if (CategoryFilter == null || NameFilter == null) return;

            string category = (CategoryFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все";
            string name = NameFilter.Text;

            string query = "SELECT * FROM Products WHERE 1=1";
            if (!string.IsNullOrEmpty(category) && category != "Все")
                query += $" AND Category = '{category}'";
            if (!string.IsNullOrEmpty(name))
                query += $" AND ProductName LIKE '%{name}%'";

            try
            {
                var products = _databaseHelper.ExecuteQuery(query, reader => new Product
                {
                    Id = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    Category = reader.GetString(2),
                    PricePerUnit = reader.GetDecimal(3),
                    QuantityInStock = reader.GetInt32(4)
                }) ?? new List<Product>(); // Если метод вернет null

                ProductsDataGrid.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}");
            }
        }



        private void ResetFilters(object sender, RoutedEventArgs e)
        {
            CategoryFilter.SelectedIndex = 0;
            NameFilter.Text = string.Empty;
            LoadData();
        }

        // Генерация сложного отчета
        private void GenerateReportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DateTime startDate = StartDatePicker.SelectedDate ?? DateTime.Now;
                DateTime endDate = EndDatePicker.SelectedDate ?? DateTime.Now;

                var reportData = GetOrderReportData(startDate, endDate);
                ExportToPdf(reportData);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации отчета: {ex.Message}");
            }
        }

        private List<OrderReport> GetOrderReportData(DateTime startDate, DateTime endDate)
        {
            string query = @"SELECT o.OrderId, o.OrderDate, c.CustomerName, SUM(od.Quantity * od.Price) AS TotalPrice 
                             FROM Orders o
                             INNER JOIN OrderDetails od ON o.OrderId = od.OrderId
                             INNER JOIN Customers c ON o.CustomerId = c.CustomerId
                             WHERE o.OrderDate BETWEEN @StartDate AND @EndDate
                             GROUP BY o.OrderId, o.OrderDate, c.CustomerName";

            var parameters = new SQLiteParameter[]
            {
                new SQLiteParameter("@StartDate", startDate),
                new SQLiteParameter("@EndDate", endDate)
            };

            return _databaseHelper.ExecuteQuery(query, reader => new OrderReport
            {
                OrderId = reader.GetInt32(0),
                OrderDate = reader.GetDateTime(1),
                CustomerName = reader.GetString(2),
                TotalPrice = reader.GetDecimal(3)
            }, parameters);
        }

        private void ExportToPdf(List<OrderReport> reportData)
        {
            string outputPath = "OrderReport.pdf";
            using (var writer = new PdfWriter(outputPath))
            using (var pdf = new PdfDocument(writer))
            {
                var document = new Document(pdf);
                document.Add(new Paragraph("Отчет по заказам").SetFontSize(18));
                document.Add(new Paragraph($"Дата генерации: {DateTime.Now:dd.MM.yyyy}").SetFontSize(12));

                foreach (var report in reportData)
                {
                    document.Add(new Paragraph($"Заказ #{report.OrderId}, Дата: {report.OrderDate:dd.MM.yyyy}")
                                 .SetFontSize(14));
                    document.Add(new Paragraph($"Клиент: {report.CustomerName}, Сумма: {report.TotalPrice:C}")
                                 .SetFontSize(12));
                }
            }

            MessageBox.Show($"Отчет сохранен: {outputPath}");
        }
    }

    public class OrderReport
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
