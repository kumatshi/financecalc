using Gazprom.Views;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Data;
using System.IO;
using OfficeOpenXml; 
using iTextSharp.text;
using iTextSharp.text.pdf; 
using Microsoft.Win32; 


namespace Gazprom
{
    public partial class MainWindow : Window
    {
        private readonly string _userRole;
        private readonly GazpromContext _context = new GazpromContext();

        public MainWindow(string userRole)
        {
            InitializeComponent();
            _userRole = userRole;
            LoadData();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; 

            ConfigureAccessByRole();
            
            TableSelectorComboBox.Items.Add("Пользователи");
            TableSelectorComboBox.Items.Add("Товары");
            TableSelectorComboBox.Items.Add("Договоры");
            TableSelectorComboBox.Items.Add("Склады");
            TableSelectorComboBox.Items.Add("Клиенты");
            TableSelectorComboBox.Items.Add("Поставки");


        }
        private void TableSelectorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TableSelectorComboBox.SelectedItem == null) return;

            string selectedTable = TableSelectorComboBox.SelectedItem.ToString();

            // Очистить DataGrid
            FilterDataGrid.ItemsSource = null;

            switch (selectedTable)
            {
                case "Пользователи":
                    FilterDataGrid.ItemsSource = _context.Users.ToList();
                    break;
                case "Товары":
                    
                    break;
                case "Договоры":
                    
                    break;
                case "Склады":
                    
                    break;
                case "Клиенты":
                    
                    break;
                case "Поставки":
                    
                    break;
                default:
                    MessageBox.Show("Неизвестная таблица", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
            }
        }


        private void LoadData()
        {
            try
            {
                
                UsersDataGrid.ItemsSource = _context.Users.ToList();
                





            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        public void ConfigureLicense()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; 
        }


        private void MapBrowser_Loaded(object sender, RoutedEventArgs e)
        {
            
            string apiKey = "d3c7d20a-0f93-45de-96c5-477f4887c8db"; 

            
            List<Location> locations = new List<Location>
            {
                new Location { Title = "Клиент 1", Latitude = 55.75, Longitude = 37.61 },
                new Location { Title = "Склад 1", Latitude = 55.76, Longitude = 37.64 }
            };

            // Формируем JavaScript-массив из списка точек
            string jsArray = "var clients = [";
            foreach (var loc in locations)
            {
                jsArray += $"{{ coords: [{loc.Latitude}, {loc.Longitude}], title: '{loc.Title}' }},";
            }
            jsArray = jsArray.TrimEnd(',') + "];";

            // HTML-код для загрузки карты с точками
            string mapHtml = $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset=""utf-8"" />
                <title>Yandex Map</title>
                <script src=""https://api-maps.yandex.ru/2.1/?apikey={apiKey}&lang=ru_RU""></script>
                <script>
                    function init() {{
                        var myMap = new ymaps.Map('map', {{
                            center: [55.751244, 37.618423], // Центр карты (Москва)
                            zoom: 10
                        }});

                        {jsArray} // Добавляем точки из C#

                        // Добавляем точки на карту
                        clients.forEach(client => {{
                            myMap.geoObjects.add(new ymaps.Placemark(client.coords, {{
                                hintContent: client.title
                            }}));
                        }});
                    }}

                    ymaps.ready(init); // Инициализация карты
                </script>
            </head>
            <body>
                <div id=""map"" style=""width: 100%; height: 100%;""></div>
            </body>
            </html>";

            // Загрузка HTML в WebBrowser
            MapBrowser.NavigateToString(mapHtml);
        }


        private void ConfigureAccessByRole()
        {
            
            if (_userRole == "Администратор")
                return;

            
            if (_userRole == "Менеджер")
            {
                AdminTab.Visibility = Visibility.Collapsed; 
            }
            
            else if (_userRole == "Оператор")
            {
                AdminTab.Visibility = Visibility.Collapsed;
                ContractsTab.Visibility = Visibility.Collapsed; 
            }
        }

        private void SetTabVisibility()
        {
            
            AdminTab.Visibility = _userRole == "Администратор" ? Visibility.Visible : Visibility.Collapsed;

            
            ContractsTab.Visibility = _userRole == "Менеджер" ? Visibility.Visible : Visibility.Collapsed;

            
            WarehouseTab.Visibility = _userRole == "Оператор" ? Visibility.Visible : Visibility.Collapsed;
        }
        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = "ExportedData.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                using (var package = new ExcelPackage())

                {
                    var worksheet = package.Workbook.Worksheets.Add("Данные");
                    var dataTable = GetDataTableFromDataGrid(UsersDataGrid); // Преобразуем DataGrid в DataTabl

                    worksheet.Cells["A1"].LoadFromDataTable(dataTable, true);
                    File.WriteAllBytes(saveFileDialog.FileName, package.GetAsByteArray());
                }
                MessageBox.Show("Данные успешно экспортированы в Excel!", "Успех");
            }
        }

        private DataTable GetDataTableFromDataGrid(DataGrid dataGrid)
        {
            var dt = new DataTable();
            foreach (var column in dataGrid.Columns)
            {
                dt.Columns.Add(column.Header.ToString());
            }

            foreach (var item in dataGrid.Items)
            {
                if (item is DataRowView row)
                {
                    dt.Rows.Add(row.Row.ItemArray);
                }
            }
            return dt;
        }
        private void ImportFromExcel_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                Title = "Выберите файл Excel"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                using (var package = new ExcelPackage(new FileInfo(openFileDialog.FileName)))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    var rowCount = worksheet.Dimension.Rows;
                    var colCount = worksheet.Dimension.Columns;

                    DataTable dt = new DataTable();

                    
                    for (int col = 1; col <= colCount; col++)
                    {
                        dt.Columns.Add(worksheet.Cells[1, col].Value?.ToString() ?? $"Column{col}");
                    }

                    
                    for (int row = 2; row <= rowCount; row++)
                    {
                        var newRow = dt.NewRow();
                        for (int col = 1; col <= colCount; col++)
                        {
                            newRow[col - 1] = worksheet.Cells[row, col].Value?.ToString();
                        }
                        dt.Rows.Add(newRow);
                    }

                    
                    UsersDataGrid.ItemsSource = dt.DefaultView;
                }

                MessageBox.Show("Данные успешно импортированы из Excel!", "Успех");
            }
        }
        private void ExportToPDF_Click(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = "ExportedData.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                Document pdfDoc = new Document(PageSize.A4);
                PdfWriter.GetInstance(pdfDoc, new FileStream(saveFileDialog.FileName, FileMode.Create));

                pdfDoc.Open();
                pdfDoc.Add(new Paragraph("Экспортированные данные из DataGrid"));
                pdfDoc.Add(new Paragraph(" "));

                PdfPTable table = new PdfPTable(UsersDataGrid.Columns.Count);
                foreach (var column in UsersDataGrid.Columns)
                {
                    table.AddCell(new Phrase(column.Header.ToString()));
                }

                foreach (var item in UsersDataGrid.Items)
                {
                    if (item is DataRowView row)
                    {
                        foreach (var cell in row.Row.ItemArray)
                        {
                            table.AddCell(new Phrase(cell?.ToString() ?? ""));
                        }
                    }
                }

                pdfDoc.Add(table);
                pdfDoc.Close();

                MessageBox.Show("Данные успешно экспортированы в PDF!", "Успех");
            }
        }




        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (_userRole != "Администратор")
            {
                MessageBox.Show("У вас нет прав для выполнения этой операции.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            MessageBox.Show("Пользователь успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        // обработчик кнопки выход
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        // обработчик кнопки О программе
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Газпром Межрегионгаз Оренбург\nСистема управления данными\nВерсия 1.0",
                            "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        // открытие окна склады
        private void OpenWarehouseWindow_Click(object sender, RoutedEventArgs e)
        {
            var warehouseWindow = new WarehouseWindow();
            warehouseWindow.ShowDialog();
        }
        // открытие окна договоры (пока не реализовано)
        private void OpenContractWindow_Click(object sender, RoutedEventArgs e)
        {
            var contractsWindow = new ContractsWindow();
            contractsWindow.ShowDialog();
        }
        // открытие окна товары (пока не реализовано)
        private void OpenProductWindow_Click(object sender, RoutedEventArgs e)
        {
            var productsWindow = new ProductsWindow();
            productsWindow.ShowDialog();
        }

    }
    
}

// Класс для хранения информации о точках
public class Location
{
    public string Title { get; set; } // Название точки
    public double Latitude { get; set; } // Широта
    public double Longitude { get; set; } // Долгота
}




