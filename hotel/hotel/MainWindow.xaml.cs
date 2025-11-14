using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace hotel
{
    public partial class MainWindow : Window
    {
        private HotelSystem _hotelSystem = new HotelSystem();

        public MainWindow()
        {
            InitializeComponent();
            LoadAvailableRooms();
        }

        private async void LoadAvailableRooms()
        {
            var rooms = await _hotelSystem.GetAvailableRoomsAsync();
            roomsListBox.ItemsSource = rooms;
        }

        private async void RegisterGuestButton_Click(object sender, RoutedEventArgs e)
        {
            var guest = new Guest
            {
                FirstName = firstNameTextBox.Text,
                LastName = lastNameTextBox.Text,
                CheckInDate = checkInDatePicker.SelectedDate.Value,
                CheckOutDate = checkOutDatePicker.SelectedDate.Value
            };
            var selectedRoom = (Room)roomsListBox.SelectedItem;
            if (selectedRoom != null)
            {
                if (await _hotelSystem.RegisterGuestAsync(guest, selectedRoom.RoomId))
                {
                    MessageBox.Show("Гость успешно зарегистрирован.");
                    LoadAvailableRooms(); 
                }
                else
                {
                    MessageBox.Show("Не удалось зарегистрировать гостя. Номер недоступен.");
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите номер.");
            }
        }

        private async void ShowCheckoutNotificationsButton_Click(object sender, RoutedEventArgs e)
        {
            var guests = await _hotelSystem.GetGuestsForCheckoutNotificationAsync();
            checkoutNotificationsListView.ItemsSource = guests;
        }

        private async void ShowOccupancyReportButton_Click(object sender, RoutedEventArgs e)
        {
            var occupiedRoomsCount = await _hotelSystem.GetOccupiedRoomsCountAsync();
            occupancyLabel.Content = $"Занято комнат: {occupiedRoomsCount}";
        }

        private async void ShowReservationsReportButton_Click(object sender, RoutedEventArgs e)
        {
            DateTime startDate = startDatePicker.SelectedDate.Value;
            DateTime endDate = endDatePicker.SelectedDate.Value;
            var reservations = await _hotelSystem.GetReservationsReportAsync(startDate, endDate);
            reservationsListView.ItemsSource = reservations;
        }

        private async void ShowRevenueReportButton_Click(object sender, RoutedEventArgs e)
        {
            DateTime startDate = startDatePicker.SelectedDate.Value;
            DateTime endDate = endDatePicker.SelectedDate.Value;
            var revenue = await _hotelSystem.GetRevenueReportAsync(startDate, endDate);
            revenueLabel.Content = $"Выручка за период: {revenue:C}";
        }
    }
}