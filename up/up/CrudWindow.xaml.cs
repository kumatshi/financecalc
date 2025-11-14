using System;
using System.Data;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace up
{
    public partial class CrudWindow : Window
    {
        private readonly string _tableName;
        private readonly string _operation;
        private readonly DataRowView _selectedRow;
        private DataGrid dataGrid;
        private string tableName;
        private string operation;

        public CrudWindow(string tableName, string operation, DataRowView selectedRow = null)
        {
            InitializeComponent();
            _tableName = tableName;
            _operation = operation;
            _selectedRow = selectedRow;

            if (_operation == "Добавить")
            {
                LoadFieldsForAdding();
            }
            else if (_operation == "Изменить" && _selectedRow != null)
            {
                LoadFieldsForEditing();
            }
            else
            {
                MessageBox.Show("Не удалось загрузить данные для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        public CrudWindow(DataGrid dataGrid, string tableName, string operation)
        {
            this.dataGrid = dataGrid;
            this.tableName = tableName;
            this.operation = operation;
        }

        private void LoadFieldsForAdding()
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = $"PRAGMA table_info({_tableName});";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string columnName = reader["name"].ToString();
                                AddField(columnName, string.Empty); // Пустое значение для нового добавления
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке полей: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void LoadFieldsForEditing()
        {
            try
            {
                foreach (DataColumn column in _selectedRow.Row.Table.Columns)
                {
                    string columnName = column.ColumnName;
                    string value = _selectedRow[columnName]?.ToString() ?? string.Empty;
                    AddField(columnName, value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных для редактирования: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void AddField(string columnName, string value)
        {
            var stackPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(5) };
            stackPanel.Children.Add(new TextBlock
            {
                Text = columnName + ":",
                Width = 120,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = (Brush)FindResource("TextBrush")
            });
            stackPanel.Children.Add(new TextBox
            {
                Name = columnName,
                Text = value,
                Width = 300,
                Background = (Brush)FindResource("PrimaryBrush"),
                Foreground = (Brush)FindResource("TextBrush")
            });
            FieldsContainer.Children.Add(stackPanel);
        }


        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                if (_operation == "Добавить")
                {
                    var columns = new List<string>();
                    var values = new List<string>();

                    foreach (StackPanel field in FieldsContainer.Children)
                    {
                        var textBox = field.Children[1] as TextBox;
                        columns.Add(textBox.Name);
                        values.Add($"'{textBox.Text}'");
                    }

                    string query = $"INSERT INTO {_tableName} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)});";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                else if (_operation == "Изменить")
                {
                    var updates = new List<string>();

                    foreach (StackPanel field in FieldsContainer.Children)
                    {
                        var textBox = field.Children[1] as TextBox;
                        updates.Add($"{textBox.Name} = '{textBox.Text}'");
                    }

                    string primaryKey = _selectedRow.Row.Table.PrimaryKey[0].ColumnName;
                    string primaryKeyValue = _selectedRow[primaryKey].ToString();

                    string query = $"UPDATE {_tableName} SET {string.Join(", ", updates)} WHERE {primaryKey} = '{primaryKeyValue}';";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("Операция выполнена успешно.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
