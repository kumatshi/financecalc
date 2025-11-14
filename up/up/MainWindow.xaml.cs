using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using OfficeOpenXml; // Ensure EPPlus is installed via NuGet
using iTextSharp.text;
using iTextSharp.text.pdf;
using up;

namespace up
{
    public partial class MainWindow : Window
    {
        private string _role;

        public MainWindow(string role)
        {
            _role = role;
            InitializeComponent();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // Fix LicenseException
            LoadTabs();
            TableSelector.ItemsSource = new string[] { "products", "suppliers", "orders", "customers", "employees" };

        }

        private void LoadTabs()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                var tabControl = TabControlMain;

                string[] tables = { "products", "suppliers", "orders", "customers", "employees", "deliveries" };
                foreach (var table in tables)
                {
                    var tabItem = new TabItem { Header = table };
                    var dataGrid = new DataGrid { IsReadOnly = false };

                    string query = $"SELECT * FROM {table}";
                    using (var command = new SQLiteCommand(query, connection))
                    {
                        using (var adapter = new SQLiteDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            dataGrid.ItemsSource = dataTable.DefaultView;
                        }
                    }

                    var stackPanel = new StackPanel();
                    stackPanel.Children.Add(dataGrid);

                    var addButton = new Button { Content = "Добавить" };
                    addButton.Click += (s, e) => OpenCrudWindow(dataGrid, table, "Добавить");
                    stackPanel.Children.Add(addButton);

                    var editButton = new Button { Content = "Изменить" };
                    editButton.Click += (s, e) => OpenCrudWindow(dataGrid, table, "Изменить");
                    stackPanel.Children.Add(editButton);

                    var deleteButton = new Button { Content = "Удалить" };
                    deleteButton.Click += (s, e) => DeleteRecord(dataGrid, table);
                    stackPanel.Children.Add(deleteButton);

                    var pdfButton = new Button { Content = "Сохранить PDF" };
                    pdfButton.Click += (s, e) => ExportToPdf(dataGrid, table);
                    stackPanel.Children.Add(pdfButton);

                    var excelButton = new Button { Content = "Сохранить Excel" };
                    excelButton.Click += (s, e) => ExportToExcel(dataGrid, table);
                    stackPanel.Children.Add(excelButton);

                    var csvButton = new Button { Content = "Сохранить CSV" };
                    csvButton.Click += (s, e) => ExportToCsv(dataGrid, table);
                    stackPanel.Children.Add(csvButton);

                    tabItem.Content = stackPanel;
                    tabControl.Items.Add(tabItem);
                }
            }
        }
        private void LoadTableButton_Click(object sender, RoutedEventArgs e)
        {
            string selectedTable = TableSelector.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedTable))
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    var dataTable = new DataTable();
                    string query = $"SELECT * FROM {selectedTable};";
                    using (var adapter = new SQLiteDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                    FilteredDataGrid.ItemsSource = dataTable.DefaultView;
                }
            }
            else
            {
                MessageBox.Show("Выберите таблицу для отображения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OpenCrudWindow(DataGrid dataGrid, string tableName, string operation)
        {
            var crudWindow = new CrudWindow(dataGrid, tableName, operation);
            crudWindow.ShowDialog();
        }
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            string tableName = ((Button)sender).Tag.ToString();
            DataGrid dataGrid = FindName($"{tableName}DataGrid") as DataGrid;

            if (dataGrid?.SelectedItem is DataRowView selectedRow)
            {
                var crudWindow = new CrudWindow(tableName, "Изменить", selectedRow); // Передаем DataRowView
                if (crudWindow.ShowDialog() == true)
                {
                    RefreshDataGrid(tableName); // Обновляем DataGrid
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string tableName = ((Button)sender).Tag.ToString();
            var crudWindow = new CrudWindow(tableName, "Добавить"); // Передаем имя таблицы
            if (crudWindow.ShowDialog() == true)
            {
                RefreshDataGrid(tableName);
            }
        }


        private void RefreshDataGrid(string tableName)
        {
            throw new NotImplementedException();
        }

        private void DeleteRecord(DataGrid dataGrid, string tableName)
        {
            if (dataGrid.SelectedItem is DataRowView selectedRow)
            {
                selectedRow.Delete();
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (var adapter = new SQLiteDataAdapter($"SELECT * FROM {tableName}", connection))
                    {
                        var commandBuilder = new SQLiteCommandBuilder(adapter);
                        adapter.Update(((DataView)dataGrid.ItemsSource).Table);
                    }
                }
                MessageBox.Show("Запись удалена.", "Удалить", MessageBoxButton.OK);
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ExportToExcel(DataGrid dataGrid, string tableName)
        {
            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = tableName + ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add(tableName);

                    for (int i = 0; i < dataGrid.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = dataGrid.Columns[i].Header.ToString();
                    }

                    int rowIndex = 2;
                    foreach (var item in dataGrid.Items)
                    {
                        if (item is DataRowView row)
                        {
                            for (int i = 0; i < dataGrid.Columns.Count; i++)
                            {
                                worksheet.Cells[rowIndex, i + 1].Value = row[dataGrid.Columns[i].Header.ToString()]?.ToString() ?? "";
                            }
                            rowIndex++;
                        }
                    }

                    package.SaveAs(new FileInfo(saveFileDialog.FileName));

                    MessageBox.Show("Отчет Excel сохранен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void ExportToCsv(DataGrid dataGrid, string tableName)
        {
            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = tableName + ".csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                using (var writer = new StreamWriter(saveFileDialog.FileName))
                {
                    var headers = dataGrid.Columns.Select(c => c.Header.ToString());
                    writer.WriteLine(string.Join(",", headers));

                    foreach (var item in dataGrid.Items)
                    {
                        if (item is DataRowView row)
                        {
                            var values = dataGrid.Columns.Select(c => row[c.Header.ToString()]?.ToString() ?? "");
                            writer.WriteLine(string.Join(",", values));
                        }
                    }
                }

                MessageBox.Show("Отчет CSV сохранен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ExportToPdf(DataGrid dataGrid, string tableName)
        {
            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = tableName + ".pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                using (var fs = new FileStream(saveFileDialog.FileName, FileMode.Create))
                {
                    var document = new Document();
                    PdfWriter.GetInstance(document, fs);
                    document.Open();

                    var pdfTable = new PdfPTable(dataGrid.Columns.Count);

                    foreach (var column in dataGrid.Columns)
                    {
                        pdfTable.AddCell(new Phrase(column.Header.ToString()));
                    }

                    foreach (var item in dataGrid.Items)
                    {
                        if (item is DataRowView row)
                        {
                            foreach (var column in dataGrid.Columns)
                            {
                                pdfTable.AddCell(row[column.Header.ToString()]?.ToString() ?? "");
                            }
                        }
                    }

                    document.Add(pdfTable);
                    document.Close();

                    MessageBox.Show("Отчет PDF сохранен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}

    