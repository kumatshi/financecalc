using System;
using System.Data;
using System.Threading.Tasks;
using Npgsql;
using Dapper;

public static class Database
{
    private static readonly string ConnectionString = AppConfig.GetConnectionString();

    public static async Task<IDbConnection> GetConnectionAsync()
    {
        var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    public static async Task TestConnectionAsync()
    {
        try
        {
            using var connection = await GetConnectionAsync();
            var result = await connection.ExecuteScalarAsync<int>("SELECT 1;");
            Console.WriteLine($"Connected to PostgreSQL: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database connection failed: {ex.Message}");
        }
    }
}
