using System;
using System.Collections.Generic;
using System.Data.SQLite;

public class DatabaseHelper
{
    private readonly string connectionString;

    public DatabaseHelper(string dbPath = "Data Source=database.db;Version=3;")
    {
        connectionString = dbPath;
    }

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
}
