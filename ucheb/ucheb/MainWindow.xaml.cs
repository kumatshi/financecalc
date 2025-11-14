using System.Windows;
using ucheb.Models;
namespace ucheb;


public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        LoadProducts(); // Загружаем данные продуктов
        LoadWarehouseStock(); // Загружаем данные складов
    }

    private void LoadProducts()
    {
        using (var context = new AppDbContext())
        {
            var products = context.Products
                                  .OrderBy(p => p.ProductName)
                                  .ToList();

            ProductsGrid.ItemsSource = products; // Отображаем данные в DataGrid
        }
      

    }

    private void LoadWarehouseStock()
    {
        using (var context = new AppDbContext())
        {
            var warehouseStock = context.WarehouseStock
                                        .GroupBy(ws => ws.WarehouseId)
                                        .Select(g => new { g.Key, TotalStock = g.Sum(ws => ws.Quantity) })
                                        .ToList();

            WarehouseGrid.ItemsSource = warehouseStock; // Отображаем данные в DataGrid
        }
    }
}
