using System.Collections.Generic;
using System.Windows;

namespace Gazprom.Views
{
    public partial class ContractsWindow : Window
    {
        public ContractsWindow()
        {
            InitializeComponent();
            LoadContracts();
        }

        private void LoadContracts()
        {
            
            var contracts = new List<Contract>
            {
                new Contract { ContractID = 1, ContractName = "Поставка газа", ContractDate = "2024-01-01", ContractAmount = 5000000 },
                new Contract { ContractID = 2, ContractName = "Доставка топлива", ContractDate = "2024-02-15", ContractAmount = 3000000 }
            };
            ContractsDataGrid.ItemsSource = contracts;
        }

        private void AddContract_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления в разработке.", "Добавить договор");
        }

        private void EditContract_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция редактирования в разработке.", "Редактировать договор");
        }

        private void DeleteContract_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция удаления в разработке.", "Удалить договор");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    public class Contract
    {
        public int ContractID { get; set; }
        public string ContractName { get; set; }
        public string ContractDate { get; set; }
        public decimal ContractAmount { get; set; }
    }
}
