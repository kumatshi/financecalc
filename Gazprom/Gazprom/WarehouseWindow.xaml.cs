using System.Windows;
using Gazprom.Models;
using Gazprom.ViewModels;

namespace Gazprom.Views
{
    public partial class WarehouseWindow : Window
    {
        private readonly WarehouseViewModel _viewModel;

        public WarehouseWindow()
        {
            InitializeComponent();
            _viewModel = new WarehouseViewModel();
            DataContext = _viewModel;
        }

        private void AddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var warehouse = new Warehouse { Address = "Новый склад", IsRented = false };
            _viewModel.AddWarehouse(warehouse);
        }

        private void EditWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (WarehousesGrid.SelectedItem is Warehouse warehouse)
            {
                warehouse.Address = "Измененный адрес";
                _viewModel.UpdateWarehouse(warehouse);
            }
        }

        private void DeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (WarehousesGrid.SelectedItem is Warehouse warehouse)
            {
                _viewModel.DeleteWarehouse(warehouse.ID);
            }
        }
    }
}
