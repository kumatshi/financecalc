using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using UserManagementApp;

public class DatabaseManager

{
    private readonly string _connectionString;

    public DatabaseManager(string dbFile)
    {
        _connectionString = $"Data Source={dbFile};Version=3;";
        if (!File.Exists(dbFile))
        {
            SQLiteConnection.CreateFile(dbFile);
            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            var command = new SQLiteCommand("CREATE TABLE Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Position TEXT NOT NULL, Salary REAL NOT NULL, Password TEXT NOT NULL)", connection);
            command.ExecuteNonQuery();
        }
    }

    public void AddUser(User user)
    {
        using var connection = new SQLiteConnection(_connectionString);
        connection.Open();
        var command = new SQLiteCommand("INSERT INTO Users (Name, Position, Salary, Password) VALUES (@Name, @Position, @Salary, @Password)", connection);
        command.Parameters.AddWithValue("@Name", user.Name);
        command.Parameters.AddWithValue("@Position", user.Position);
        command.Parameters.AddWithValue("@Salary", user.Salary);
        command.Parameters.AddWithValue("@Password", user.Password); // Используем обычный текст
        command.ExecuteNonQuery();
    }

    public void RemoveUser(int id)
    {
        using var connection = new SQLiteConnection(_connectionString);
        connection.Open();
        var command = new SQLiteCommand("DELETE FROM Users WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }

    public void UpdateUser(User user)
    {
        using var connection = new SQLiteConnection(_connectionString);
        connection.Open();
        var command = new SQLiteCommand("UPDATE Users SET Name = @Name, Position = @Position, Salary = @Salary, Password = @Password WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", user.Id);
        command.Parameters.AddWithValue("@Name", user.Name);
        command.Parameters.AddWithValue("@Position", user.Position);
        command.Parameters.AddWithValue("@Salary", user.Salary);
        command.Parameters.AddWithValue("@Password", HashPassword(user.Password));
        command.ExecuteNonQuery();
    }

    public List<User> GetUsers()
    {
        var users = new List<User>();
        using var connection = new SQLiteConnection(_connectionString);
        connection.Open();
        var command = new SQLiteCommand("SELECT * FROM Users", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new User
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Position = reader.GetString(2),
                Salary = reader.GetDecimal(3),
                Password = reader.GetString(4)
            });
        }
        return users;
    }

    private string HashPassword(string password)
    {
        // Генерация соли
        using var hmac = new System.Security.Cryptography.HMACSHA256();
        byte[] salt = new byte[16];
        using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        // Хэширование пароля с использованием соли
        byte[] hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password + Convert.ToBase64String(salt)));

        // Возвращаем соль и хэш в строковом формате
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }
    public void AddTestUser()
    {
        using var connection = new SQLiteConnection(_connectionString);
        connection.Open();
        var command = new SQLiteCommand("INSERT INTO Users (Name, Position, Salary, Password) VALUES ('TestUser', 'Admin', 50000, 'password123')", connection);
        command.ExecuteNonQuery();
    }

}