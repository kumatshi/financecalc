using System.Windows;
using System.Linq;
using RestaurantApp;
using RestaurantApp;
using System.Windows.Controls;

namespace RestaurantApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (var context = new RestaurantContext())
            {
                OrdersDataGrid.ItemsSource = context.Orders.ToList();
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var orderWindow = new OrderWindow();
            if (orderWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                var orderWindow = new OrderWindow(selectedOrder);
                if (orderWindow.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is Order selectedOrder)
            {
                using (var context = new RestaurantContext())
                {
                    context.Orders.Remove(selectedOrder);
                    context.SaveChanges();
                }
                LoadOrders();
            }
        }
        private void OpenAddUserWindow(object sender, RoutedEventArgs e)
        {
            var addUserWindow = new AddUserWindow();
            addUserWindow.ShowDialog();
        }

    }
}
