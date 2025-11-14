using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using HotelManagement.Models;

namespace HotelManagement.Managers
{
    public static class GuestManager
    {
        public static async Task<IEnumerable<Guest>> GetAllGuestsAsync()
        {
            using var connection = await Database.GetConnectionAsync();
            return await connection.QueryAsync<Guest>("SELECT * FROM guests");
        }

        public static async Task<Guest> GetGuestByIdAsync(int id)
        {
            using var connection = await Database.GetConnectionAsync();
            return await connection.QuerySingleOrDefaultAsync<Guest>("SELECT * FROM guests WHERE id = @Id", new { Id = id });
        }

        public static async Task AddGuestAsync(Guest guest)
        {
            using var connection = await Database.GetConnectionAsync();
            await connection.ExecuteAsync(
                "INSERT INTO guests (full_name, phone, email, check_in_date, check_out_date) VALUES (@FullName, @Phone, @Email, @CheckInDate, @CheckOutDate)",
                guest);
        }

        // Реализуйте другие методы для обновления и удаления гостей
    }
}