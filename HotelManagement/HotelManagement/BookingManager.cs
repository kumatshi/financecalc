using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using HotelManagement.Models;

namespace HotelManagement.Managers
{
    public static class BookingManager
    {
        public static async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            using var connection = await Database.GetConnectionAsync();
            return await connection.QueryAsync<Booking>("SELECT * FROM bookings");
        }

        public static async Task AddBookingAsync(Booking booking)
        {
            using var connection = await Database.GetConnectionAsync();
            await connection.ExecuteAsync(
                "INSERT INTO bookings (guest_id, room_id, check_in, check_out, status) VALUES (@GuestId, @RoomId, @CheckIn, @CheckOut, @Status)",
                booking);
        }

        public static async Task UpdateBookingStatusAsync(int bookingId, string status)
        {
            using var connection = await Database.GetConnectionAsync();
            await connection.ExecuteAsync(
                "UPDATE bookings SET status = @Status WHERE id = @BookingId",
                new { BookingId = bookingId, Status = status });
        }

        // Реализуйте другие методы для работы с бронированием
    }
}