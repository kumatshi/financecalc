using System.Windows;
using RestaurantApp;
using RestaurantApp;
using System.Windows.Controls;

namespace RestaurantApp
{
    public partial class OrderWindow : Window
    {
        private Order _order;

        public OrderWindow(Order order = null)
        {
            InitializeComponent();
            _order = order ?? new Order();

            if (order != null)
            {
                DishNameTextBox.Text = order.DishName;
                QuantityTextBox.Text = order.Quantity.ToString();
                ClientTextBox.Text = order.Client;
                DatePicker.SelectedDate = order.Date;
                StatusComboBox.SelectedItem = order.Status;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _order.DishName = DishNameTextBox.Text;
            _order.Quantity = int.Parse(QuantityTextBox.Text);
            _order.Client = ClientTextBox.Text;
            _order.Date = DatePicker.SelectedDate.Value;
            _order.Status = (string)((ComboBoxItem)StatusComboBox.SelectedItem).Content;

            using (var context = new RestaurantContext())
            {
                if (_order.OrderId == 0)
                {
                    context.Orders.Add(_order);
                }
                else
                {
                    context.Orders.Update(_order);
                }
                context.SaveChanges();
            }
            DialogResult = true;
            Close();
        }
    }
}