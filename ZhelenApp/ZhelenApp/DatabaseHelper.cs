using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace ZhelenApp
{
    public class DatabaseHelper
    {
        private readonly string connectionString = "Data Source=ZhelenDatabase.sqlite;Version=3;";

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public List<T> ExecuteQuery<T>(string query, Func<SQLiteDataReader, T> map, params (string, object)[] parameters)
        {
            var result = new List<T>();
            using (var connection = GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    foreach (var (name, value) in parameters)
                        command.Parameters.AddWithValue(name, value);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(map(reader));
                        }
                    }
                }
            }
            return result;
        }
    }
}
