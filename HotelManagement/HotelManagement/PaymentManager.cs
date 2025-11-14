using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using HotelManagement.Models;

namespace HotelManagement.Managers
{
    public static class PaymentManager
    {
        public static async Task AddPaymentAsync(Payment payment)
        {
            using var connection = await Database.GetConnectionAsync();
            await connection.ExecuteAsync(
                "INSERT INTO payments (booking_id, amount, payment_date, payment_method) VALUES (@BookingId, @Amount, @PaymentDate, @PaymentMethod)",
                payment);
        }

        public static async Task<IEnumerable<Payment>> GetPaymentsByBookingIdAsync(int bookingId)
        {
            using var connection = await Database.GetConnectionAsync();
            return await connection.QueryAsync<Payment>("SELECT * FROM payments WHERE booking_id = @BookingId", new { BookingId = bookingId });
        }

        // Реализуйте другие методы для работы с платежами
    }
}