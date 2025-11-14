using System;
using System.Collections.Generic;
using Npgsql;
using static WpfApp2.MainWindow;

public class DataAccess
{
    private readonly string _connectionString = "Host=localhost;Port=5432;Username=postgres;Password=password;Database=var20";

    // Добавить новый объект недвижимости
    public void ДобавитьОбъект(ОбъектНедвижимости объект)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("INSERT INTO ОбъектыНедвижимости (адрес, цена, площадь, доступен_для_просмотра) VALUES (@адрес, @цена, @площадь, @доступен)", conn);
        cmd.Parameters.AddWithValue("адрес", объект.Адрес);
        cmd.Parameters.AddWithValue("цена", объект.Цена);
        cmd.Parameters.AddWithValue("площадь", объект.Площадь);
        cmd.Parameters.AddWithValue("доступен", объект.ДоступенДляПросмотра);
        cmd.ExecuteNonQuery();
    }

    // Зарегистрировать нового агента
    public void ДобавитьАгента(Агент агент)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("INSERT INTO Агенты (имя, телефон, email) VALUES (@имя, @телефон, @email)", conn);
        cmd.Parameters.AddWithValue("имя", агент.Имя);
        cmd.Parameters.AddWithValue("телефон", агент.Телефон);
        cmd.Parameters.AddWithValue("email", агент.Email);
        cmd.ExecuteNonQuery();
    }

    // Создать новую сделку
    public void СоздатьСделку(Сделка сделка)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("INSERT INTO Сделки (объект_id, агент_id, клиент_id, дата, цена) VALUES (@объект_id, @агент_id, @клиент_id, @дата, @цена)", conn);
        cmd.Parameters.AddWithValue("объект_id", сделка.ОбъектId);
        cmd.Parameters.AddWithValue("агент_id", сделка.АгентId);
        cmd.Parameters.AddWithValue("клиент_id", сделка.КлиентId);
        cmd.Parameters.AddWithValue("дата", сделка.Дата);
        cmd.Parameters.AddWithValue("цена", сделка.Цена);
        cmd.ExecuteNonQuery();
    }

    // Обновить информацию о клиенте
    public void ОбновитьКлиента(Клиент клиент)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("UPDATE Клиенты SET имя = @имя, телефон = @телефон, email = @email WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("имя", клиент.Имя);
        cmd.Parameters.AddWithValue("телефон", клиент.Телефон);
        cmd.Parameters.AddWithValue("email", клиент.Email);
        cmd.Parameters.AddWithValue("id", клиент.Id);
        cmd.ExecuteNonQuery();
    }

    // Получить список всех объектов, доступных для просмотра
    public List<ОбъектНедвижимости> ПолучитьДоступныеОбъекты()
    {
        var объекты = new List<ОбъектНедвижимости>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("SELECT * FROM ОбъектыНедвижимости WHERE доступен_для_просмотра = true", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            объекты.Add(new ОбъектНедвижимости
            {
                Id = reader.GetInt32(0),
                Адрес = reader.GetString(1),
                Цена = reader.GetDecimal(2),
                Площадь = reader.GetDecimal(3),
                ДоступенДляПросмотра = reader.GetBoolean(4)
            });
        }
        return объекты;
    }
}