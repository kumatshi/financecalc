using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

public class HotelSystem
{
    private readonly string _connectionString;

    public HotelSystem()
    {
        _connectionString = ConfigurationManager.ConnectionStrings["HotelDB"].ConnectionString;
    }

    // Метод для получения свободных номеров
    public async Task<List<Room>> GetAvailableRoomsAsync()
    {
        using (var context = new HotelContext(_connectionString))
        {
            return await context.Rooms.Where(r => r.Status == RoomStatus.Available).ToListAsync();
        }
    }

    // Регистрация постояльца
    public async Task<bool> RegisterGuestAsync(Guest guest, int roomId)
    {
        using (var context = new HotelContext(_connectionString))
        {
            var room = await context.Rooms.FindAsync(roomId);
            if (room == null || room.Status != RoomStatus.Available)
            {
                return false; // Номер не доступен или не существует
            }

            guest.RoomId = roomId;
            room.Status = RoomStatus.Occupied;
            context.Guests.Add(guest);
            await context.SaveChangesAsync();
            return true;
        }
    }

    // Напоминание о съезде за 2 дня
    public async Task<List<Guest>> GetGuestsForCheckoutNotificationAsync()
    {
        using (var context = new HotelContext(_connectionString))
        {
            var twoDaysFromNow = DateTime.Now.AddDays(2).Date;
            return await context.Guests
                .Where(g => g.CheckOutDate == twoDaysFromNow)
                .ToListAsync();
        }
    }

    // Отчет по занятым номерам
    public async Task<int> GetOccupiedRoomsCountAsync()
    {
        using (var context = new HotelContext(_connectionString))
        {
            return await context.Rooms.CountAsync(r => r.Status == RoomStatus.Occupied);
        }
    }

    // Отчет по сдаче номеров за период
    public async Task<List<Reservation>> GetReservationsReportAsync(DateTime startDate, DateTime endDate)
    {
        using (var context = new HotelContext(_connectionString))
        {
            return await context.Reservations
                .Where(r => r.CheckInDate >= startDate && r.CheckInDate <= endDate)
                .ToListAsync();
        }
    }

    // Отчет о выручке за период времени
    public async Task<decimal> GetRevenueReportAsync(DateTime startDate, DateTime endDate)
    {
        using (var context = new HotelContext(_connectionString))
        {
            return await context.Reservations
                .Where(r => r.CheckInDate >= startDate && r.CheckInDate <= endDate)
                .Join(context.Rooms, res => res.RoomId, room => room.RoomId, (res, room) => new { res, room })
                .SumAsync(x => x.room.Price);
        }
    }
}