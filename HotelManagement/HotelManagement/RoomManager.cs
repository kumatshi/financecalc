using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using HotelManagement.Models;

namespace HotelManagement.Managers
{
    public static class RoomManager
    {
        public static async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            using var connection = await Database.GetConnectionAsync();
            return await connection.QueryAsync<Room>("SELECT * FROM rooms");
        }

        public static async Task<Room> GetRoomByIdAsync(int id)
        {
            using var connection = await Database.GetConnectionAsync();
            return await connection.QuerySingleOrDefaultAsync<Room>("SELECT * FROM rooms WHERE id = @Id", new { Id = id });
        }

        public static async Task UpdateRoomAvailabilityAsync(int roomId, bool isAvailable)
        {
            using var connection = await Database.GetConnectionAsync();
            await connection.ExecuteAsync(
                "UPDATE rooms SET is_available = @IsAvailable WHERE id = @RoomId",
                new { RoomId = roomId, IsAvailable = isAvailable });
        }

        // Реализуйте другие методы для добавления и удаления комнат
    }
}