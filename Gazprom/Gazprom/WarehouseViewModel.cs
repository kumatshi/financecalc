using System.Collections.ObjectModel;
using Gazprom.Models;

namespace Gazprom.ViewModels
{
    public class WarehouseViewModel
    {
        public ObservableCollection<Warehouse> Warehouses { get; set; }

        public WarehouseViewModel()
        {
            Warehouses = new ObservableCollection<Warehouse>();
            LoadWarehouses();
        }

        private void LoadWarehouses()
        {
            string query = "SELECT id, address, isrented FROM Warehouses";
            var warehouses = App.DbHelper.ExecuteQuery<Warehouse>(query);
            Warehouses.Clear();
            foreach (var warehouse in warehouses)
            {
                Warehouses.Add(warehouse);
            }
        }

        public void AddWarehouse(Warehouse warehouse)
        {
            string query = "INSERT INTO Warehouses (address, isrented) VALUES (@Address, @IsRented)";
            App.DbHelper.ExecuteCommand(query, warehouse);
            LoadWarehouses();
        }

        public void UpdateWarehouse(Warehouse warehouse)
        {
            string query = "UPDATE Warehouses SET address = @Address, isrented = @IsRented WHERE id = @ID";
            App.DbHelper.ExecuteCommand(query, warehouse);
            LoadWarehouses();
        }

        public void DeleteWarehouse(int warehouseId)
        {
            string query = "DELETE FROM Warehouses WHERE id = @ID";
            App.DbHelper.ExecuteCommand(query, new { ID = warehouseId });
            LoadWarehouses();
        }
    }
}
