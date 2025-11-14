using System;
using System.Windows;
using System.Linq;
using System.Collections.Generic;

namespace exambdd
{
    public partial class MainWindow : Window
    {
        private DatabaseHelper dbHelper = new DatabaseHelper();

        public MainWindow()
        {
            InitializeComponent();
            LoadWorkers();
            LoadMachines();
            LoadProductionRecords();
        }

        private void LoadWorkers()
        {
            string query = "SELECT * FROM Workers";
            var workers = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Position = reader.GetString(2),
                HiringDate = reader.GetDateTime(3)
            });
            WorkersGrid.ItemsSource = workers;
        }

        private void LoadMachines()
        {
            string query = "SELECT * FROM Machines";
            var machines = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                Type = reader.GetString(1),
                Status = reader.GetString(2),
                PurchaseDate = reader.GetDateTime(3)
            });
            MachinesGrid.ItemsSource = machines;
        }

        private void LoadProductionRecords()
        {
            string query = @"SELECT r.id, w.name AS WorkerName, m.type AS MachineType, r.production_date, r.quantity, r.time_spent
                             FROM ProductionRecords r
                             JOIN Workers w ON r.worker_id = w.id
                             JOIN Machines m ON r.machine_id = m.id";
            var records = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                WorkerName = reader.GetString(1),
                MachineType = reader.GetString(2),
                ProductionDate = reader.GetDateTime(3),
                Quantity = reader.GetInt32(4),
                TimeSpent = reader.GetDecimal(5)
            });
            ProductionGrid.ItemsSource = records;
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            var reportWindow = new ReportWindow();
            reportWindow.Show();
        }
    }
}
