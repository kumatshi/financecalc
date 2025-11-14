using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;

namespace WpfApp3
{
    public class RealEstateContext
    {
        private string connectionString = "Data Source=real_estate.db;Version=3;";

        // Добавить новый объект недвижимости
        public void AddОбъектНедвижимости(ОбъектНедвижимости объект)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO ОбъектыНедвижимости (адрес, цена, площадь, доступен_для_просмотра, название) VALUES (@адрес, @цена, @площадь, @доступен_для_просмотра, @название)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@адрес", объект.Адрес);
                    command.Parameters.AddWithValue("@цена", объект.Цена);
                    command.Parameters.AddWithValue("@площадь", объект.Площадь);
                    command.Parameters.AddWithValue("@доступен_для_просмотра", объект.ДоступенДляПросмотра);
                    command.Parameters.AddWithValue("@название", объект.Название);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Получить список объектов недвижимости, доступных для просмотра
        public List<ОбъектНедвижимости> GetОбъектыНедвижимостиДляПросмотра()
        {
            var объекты = new List<ОбъектНедвижимости>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM ОбъектыНедвижимости WHERE доступен_для_просмотра = 1";
                using (var command = new SQLiteCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        объекты.Add(new ОбъектНедвижимости
                        {
                            Id = reader.GetInt32(0),
                            Адрес = reader.GetString(1),
                            Цена = reader.GetDecimal(2),
                            Площадь = reader.GetDecimal(3),
                            ДоступенДляПросмотра = reader.GetBoolean(4),
                            Название = reader.GetString(5)
                        });
                    }
                }
            }
            return объекты;
        }

        // Добавить нового агента
        public void AddАгент(Агент агент)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Агенты (имя, телефон, email, название) VALUES (@имя, @телефон, @email, @название)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@имя", агент.Имя);
                    command.Parameters.AddWithValue("@телефон", агент.Телефон);
                    command.Parameters.AddWithValue("@email", агент.Email);
                    command.Parameters.AddWithValue("@название", агент.Название);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Обновить информацию о клиенте
        public void UpdateКлиента(Клиент клиент)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Клиенты SET имя = @имя, телефон = @телефон, email = @email WHERE id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@имя", клиент.Имя);
                    command.Parameters.AddWithValue("@телефон", клиент.Телефон);
                    command.Parameters.AddWithValue("@email", клиент.Email);
                    command.Parameters.AddWithValue("@id", клиент.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Получить список агентов
        public List<Агент> GetАгенты()
        {
            var агенты = new List<Агент>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Агенты";
                using (var command = new SQLiteCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        агенты.Add(new Агент
                        {
                            Id = reader.GetInt32(0),
                            Имя = reader.GetString(1),
                            Телефон = reader.GetString(2),
                            Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Название = reader.GetString(4)
                        });
                    }
                }
            }
            return агенты;
        }

        // Получить список клиентов
        public List<Клиент> GetКлиенты()
        {
            var клиенты = new List<Клиент>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Клиенты";
                using (var command = new SQLiteCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        клиенты.Add(new Клиент
                        {
                            Id = reader.GetInt32(0),
                            Имя = reader.GetString(1),
                            Телефон = reader.GetString(2),
                            Email = reader.IsDBNull(3) ? null : reader.GetString(3)
                        });
                    }
                }
            }
            return клиенты;
        }

        // Добавить новый просмотр
        public void AddПросмотр(Просмотр просмотр)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Просмотры (объект_id, клиент_id, дата) VALUES (@объект_id, @клиент_id, @дата)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@объект_id", просмотр.ОбъектId);
                    command.Parameters.AddWithValue("@клиент_id", просмотр.КлиентId);
                    command.Parameters.AddWithValue("@дата", просмотр.Дата);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Получить список просмотров
        public List<Просмотр> GetПросмотры()
        {
            var просмотры = new List<Просмотр>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Просмотры";
                using (var command = new SQLiteCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        просмотры.Add(new Просмотр
                        {
                            Id = reader.GetInt32(0),
                            ОбъектId = reader.GetInt32(1),
                            КлиентId = reader.GetInt32(2),
                            Дата = reader.GetDateTime(3)
                        });
                    }
                }
            }
            return просмотры;
        }

        // Удалить сделку
        public void DeleteСделку(int сделкаId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Сделки WHERE id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", сделкаId);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Получить список сделок
        public List<Сделка> GetСделки()
        {
            var сделки = new List<Сделка>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Сделки";
                using (var command = new SQLiteCommand(query, connection))
                {
                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        сделки.Add(new Сделка
                        {
                            Id = reader.GetInt32(0),
                            ОбъектId = reader.GetInt32(1),
                            АгентId = reader.GetInt32(2),
                            КлиентId = reader.GetInt32(3),
                            Дата = reader.GetDateTime(4),
                            Цена = reader.GetDecimal(5),
                            Название = reader.GetString(6)
                        });
                    }
                }
            }
            return сделки;
        }
    }



    // Модели для работы с таблицами
    public class ОбъектНедвижимости
    {
        public int Id { get; set; }
        public string Адрес { get; set; }
        public decimal Цена { get; set; }
        public decimal Площадь { get; set; }
        public bool ДоступенДляПросмотра { get; set; }
        public string Название { get; set; }
    }

    public class Агент
    {
        public int Id { get; set; }
        public string Имя { get; set; }
        public string Телефон { get; set; }
        public string Email { get; set; }
        public string Название { get; set; }
    }

    public class Сделка
    {
        public int Id { get; set; }
        public int ОбъектId { get; set; }
        public int АгентId { get; set; }
        public int КлиентId { get; set; }
        public DateTime Дата { get; set; }
        public decimal Цена { get; set; }
        public string Название { get; set; }
    }

    public class Клиент
    {
        public int Id { get; set; }
        public string Имя { get; set; }
        public string Телефон { get; set; }
        public string Email { get; set; }
    }
    public class Просмотр
    {
        public int Id { get; set; }
        public int ОбъектId { get; set; }
        public int КлиентId { get; set; }
        public DateTime Дата { get; set; }
    }
}

