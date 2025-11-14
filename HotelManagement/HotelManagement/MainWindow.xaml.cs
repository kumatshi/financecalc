using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Threading.Tasks;
using HotelManagement.Models;
using HotelManagement.Managers;

namespace HotelManagement
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void GetAllGuests_Click(object sender, RoutedEventArgs e)
        {
            var guests = await GuestManager.GetAllGuestsAsync();
            resultTextBox.Text = string.Join(Environment.NewLine, guests.Select(g => $"{g.Id}: {g.FullName}"));
        }

        private async void AddGuest_Click(object sender, RoutedEventArgs e)
        {
            // Здесь вы должны запросить данные у пользователя через UI, например, через окно ввода данных.
            // Для примера, используем статичные данные:
            var guest = new Guest
            {
                FullName = "John Doe",
                Phone = "1234567890",
                Email = "john@example.com",
                CheckInDate = DateTime.Now,
                CheckOutDate = DateTime.Now.AddDays(3)
            };
            await GuestManager.AddGuestAsync(guest);
            resultTextBox.Text = "Guest added successfully.";
        }

        private async void GetAllRooms_Click(object sender, RoutedEventArgs e)
        {
            var rooms = await RoomManager.GetAllRoomsAsync();
            resultTextBox.Text = string.Join(Environment.NewLine, rooms.Select(r => $"{r.Id}: {r.Number} - {r.Type}"));
        }

        private async void UpdateRoomAvailability_Click(object sender, RoutedEventArgs e)
        {
            // Здесь также предполагается, что пользователь вводит данные через UI.
            await RoomManager.UpdateRoomAvailabilityAsync(1, false); // Пример: обновляем доступность комнаты с ID 1
            resultTextBox.Text = "Room availability updated.";
        }

        private async void AddBooking_Click(object sender, RoutedEventArgs e)
        {
            var booking = new Booking
            {
                GuestId = 1,
                RoomId = 1,
                CheckIn = DateTime.Now,
                CheckOut = DateTime.Now.AddDays(2),
                Status = "Active"
            };
            await BookingManager.AddBookingAsync(booking);
            resultTextBox.Text = "Booking added successfully.";
        }

        private async void AddPayment_Click(object sender, RoutedEventArgs e)
        {
            var payment = new Payment
            {
                BookingId = 1,
                Amount = 100.00m,
                PaymentDate = DateTime.Now,
                PaymentMethod = "Card"
            };
            await PaymentManager.AddPaymentAsync(payment);
            resultTextBox.Text = "Payment added successfully.";
        }
    }
}