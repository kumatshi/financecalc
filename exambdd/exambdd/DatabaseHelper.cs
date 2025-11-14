using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

public class DatabaseHelper
{
    private readonly string connectionString;

    public DatabaseHelper(string dbPath = "Data Source=database.db;Version=3;")
    {
        connectionString = dbPath;
    }

    /// <summary>
    /// Выполняет запрос, возвращающий данные.
    /// </summary>
    public List<T> ExecuteQuery<T>(string query, Func<SQLiteDataReader, T> transform)
    {
        var results = new List<T>();

        using (var connection = new SQLiteConnection(connectionString))
        {
            connection.Open();

            using (var command = new SQLiteCommand(query, connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(transform(reader));
                    }
                }
            }
        }

        return results;
    }

    /// <summary>
    /// Выполняет запрос без возврата данных.
    /// </summary>
    public int ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
    {
        using (var connection = new SQLiteConnection(connectionString))
        {
            connection.Open();

            using (var command = new SQLiteCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value);
                    }
                }

                return command.ExecuteNonQuery();
            }
        }
    }

    /// <summary>
    /// Выполняет запрос, возвращающий одно значение.
    /// </summary>
    public object ExecuteScalar(string query, Dictionary<string, object> parameters = null)
    {
        using (var connection = new SQLiteConnection(connectionString))
        {
            connection.Open();

            using (var command = new SQLiteCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        command.Parameters.AddWithValue(param.Key, param.Value);
                    }
                }

                return command.ExecuteScalar();
            }
        }
    }
}
