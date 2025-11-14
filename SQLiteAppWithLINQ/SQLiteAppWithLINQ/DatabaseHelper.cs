using Microsoft.Data.Sqlite;
using SQLiteAppWithLINQ;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

public class DatabaseHelper
{
    private readonly string connectionString = "Data Source=zhelen.sqlite;Version=3;";

    // Получение подключения к базе данных
    public SQLiteConnection GetConnection()
    {
        return new SQLiteConnection(connectionString);
    }

    // Выполнение запроса без возвращаемых данных
    public void ExecuteNonQuery(string query)
    {
        using (var connection = GetConnection())
        {
            connection.Open();
            using (var command = new SQLiteCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }

    // Выполнение запроса с возвращаемыми данными
    public List<T> ExecuteQuery<T>(string query, Func<SQLiteDataReader, T> readFunc)
    {
        var list = new List<T>();
        using (var connection = GetConnection())
        {
            connection.Open();
            using (var command = new SQLiteCommand(query, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(readFunc(reader));
                }
            }
        }
        return list;
    }
    public int ExecuteScalar(string query, SQLiteParameter[] parameters)
    {
        using (var connection = GetConnection())
        {
            connection.Open();
            using (var command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddRange(parameters);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }

    internal List<OrderReport> ExecuteQuery(string query, Func<SQLiteDataReader, OrderReport> value, SQLiteParameter[] parameters)
    {
        throw new NotImplementedException();
    }
}
