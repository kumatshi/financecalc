using System.Collections.ObjectModel;
using System.Linq;
using WpfAppDatabase.Models;

namespace WpfAppDatabase.ViewModels
{
    public class WarehouseViewModel
    {
        private readonly DatabaseHelper _databaseHelper;

        public ObservableCollection<Warehouse> Warehouses { get; set; }

        public WarehouseViewModel(DatabaseHelper databaseHelper)
        {
            _databaseHelper = databaseHelper;
            Warehouses = new ObservableCollection<Warehouse>();
            LoadWarehouses();
        }

        private void LoadWarehouses()
        {
            string query = "SELECT id, address, isrented FROM Warehouses";
            var warehouses = _databaseHelper.ExecuteQuery<Warehouse>(query);
            Warehouses.Clear();
            foreach (var warehouse in warehouses)
                Warehouses.Add(warehouse);
        }

        public void AddWarehouse(Warehouse warehouse)
        {
            string query = "INSERT INTO Warehouses (address, isrented) VALUES (@Address, @IsRented)";
            _databaseHelper.ExecuteCommand(query, warehouse);
            LoadWarehouses();
        }

        public void UpdateWarehouse(Warehouse warehouse)
        {
            string query = "UPDATE Warehouses SET address = @Address, isrented = @IsRented WHERE id = @ID";
            _databaseHelper.ExecuteCommand(query, warehouse);
            LoadWarehouses();
        }

        public void DeleteWarehouse(int warehouseId)
        {
            string query = "DELETE FROM Warehouses WHERE id = @ID";
            _databaseHelper.ExecuteCommand(query, new { ID = warehouseId });
            LoadWarehouses();
        }
    }
}
