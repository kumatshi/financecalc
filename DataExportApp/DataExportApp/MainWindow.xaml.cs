using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace DataExportApp
{
    public partial class MainWindow : Window
    {
        private readonly DatabaseHelper dbHelper;

        public MainWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT * FROM Workers"; 
            var data = dbHelper.ExecuteQuery(query, reader => new
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Position = reader.GetString(2),
                HiringDate = reader.GetDateTime(3).ToShortDateString()
            });
            dataGrid.ItemsSource = data;
        }

        private void ExportToPdf_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string filePath = "WorkersReport.pdf";
                ExportDataToPdf(filePath);
                MessageBox.Show($"Данные успешно экспортированы в PDF: {filePath}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportDataToPdf(string filePath)
        {
            var data = dataGrid.ItemsSource;

            if (data == null)
            {
                throw new InvalidOperationException("Нет данных для экспорта.");
            }

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                
                var doc = new iTextSharp.text.Document(PageSize.A4);
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                
                var header = new iTextSharp.text.Paragraph("Отчет о сотрудниках")
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20
                };
                doc.Add(header);

                
                PdfPTable table = new PdfPTable(dataGrid.Columns.Count);
                table.WidthPercentage = 100;

                
                foreach (var column in dataGrid.Columns)
                {
                    table.AddCell(new Phrase(column.Header.ToString()));
                }

                
                foreach (var item in data)
                {
                    foreach (var column in dataGrid.Columns)
                    {
                        string cellValue = column.GetCellContent(item) is TextBlock textBlock ? textBlock.Text : string.Empty;
                        table.AddCell(new Phrase(cellValue));
                    }
                }

                doc.Add(table);
                doc.Close();
            }
        }
    }
}
