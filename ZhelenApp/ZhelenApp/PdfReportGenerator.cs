using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Kernel.Font;
using System;
using System.Collections.Generic;
using System.IO;
using ZhelenApp;
using System.Windows;

public class PdfReportGenerator
{
    private readonly DatabaseHelper databaseHelper;

    public PdfReportGenerator(DatabaseHelper dbHelper)
    {
        databaseHelper = dbHelper;
    }

    // Метод для генерации PDF отчета для всех таблиц
    public void ExportToPDF(string tableName)
    {
        try
        {
            // Получаем SQL-запрос и данные для выбранной таблицы
            string query = GetQueryForTable(tableName);
            var data = GetDataFromTable(query, tableName);

            // Указываем путь для сохранения PDF
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), $"{tableName}_отчет.pdf");

            // Создаем PDF файл
            using (var writer = new PdfWriter(filePath))
            {
                using (var pdf = new PdfDocument(writer))
                {
                    var document = new Document(pdf);
                    document.Add(new Paragraph($"{tableName} Report"));

                    // Добавление данных в PDF
                    foreach (var item in data)
                    {
                        string row = GetRowData(item, tableName);
                        document.Add(new Paragraph(row));
                    }
                }
            }

            MessageBox.Show($"PDF report for {tableName} generated successfully at {filePath}");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error generating PDF report: {ex.Message}");
        }
    }

    // Получаем SQL-запрос для каждой таблицы
    private string GetQueryForTable(string tableName)
    {
        switch (tableName.ToLower())
        {
            case "products":
                return "SELECT * FROM products";
            case "customers":
                return "SELECT * FROM customers";
            case "orders":
                return "SELECT * FROM orders";
            // Добавьте другие таблицы по мере необходимости
            default:
                throw new ArgumentException("Invalid table name");
        }
    }

    // Получаем данные из базы данных для указанной таблицы
    private IEnumerable<dynamic> GetDataFromTable(string query, string tableName)
    {
        switch (tableName.ToLower())
        {
            case "products":
                return databaseHelper.ExecuteQuery<Product>(query, reader => new Product
                {
                    ProductName = reader["product_name"].ToString(),
                    Category = reader["category"].ToString(),
                    PricePerUnit = Convert.ToDecimal(reader["price_per_unit"]),
                    QuantityInStock = Convert.ToInt32(reader["quantity_in_stock"])
                });

            case "customers":
                return databaseHelper.ExecuteQuery<Customer>(query, reader => new Customer
                {
                    CustomerName = reader["customer_name"].ToString(),
                    ContactPerson = reader["contact_person"].ToString(),
                    PhoneNumber = reader["phone_number"].ToString(),
                    Address = reader["address"].ToString()
                });

            case "orders":
                return databaseHelper.ExecuteQuery<Order>(query, reader => new Order
                {
                    OrderId = Convert.ToInt32(reader["order_id"]),
                    CustomerId = Convert.ToInt32(reader["customer_id"]),
                    OrderDate = Convert.ToDateTime(reader["order_date"]),
                    DeliveryDate = reader["delivery_date"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(reader["delivery_date"]),
                    TotalPrice = Convert.ToDecimal(reader["total_price"])
                });

            // Добавьте другие таблицы по мере необходимости
            default:
                throw new ArgumentException("Invalid table name");
        }
    }

    // Генерация строки данных для записи в PDF в зависимости от таблицы
    private string GetRowData(dynamic item, string tableName)
    {
        switch (tableName.ToLower())
        {
            case "products":
                return $"{item.ProductName} - {item.Category} - {item.PricePerUnit:C} - {item.QuantityInStock}";
            case "customers":
                return $"{item.CustomerName} - {item.ContactPerson} - {item.PhoneNumber} - {item.Address}";
            case "orders":
                return $"Order {item.OrderId} - Customer {item.CustomerId} - Date: {item.OrderDate.ToShortDateString()} - Total: {item.TotalPrice:C}";
            default:
                return string.Empty;
        }
    }
}
