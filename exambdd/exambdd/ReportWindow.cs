using System.IO;
using System.Reflection.Metadata;
using System.Windows.Documents;
using iTextSharp.text;
using iTextSharp.text.pdf;
namespace exambdd;

public class ReportGenerator
{
    public void ExportToPdf(string filePath, List<ProductionRecord> records)
    {
        var doc = new Document();
        PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
        doc.Open();

        doc.Add(new Paragraph("Production Report"));
        doc.Add(new Paragraph($"Generated on: {DateTime.Now}"));
        doc.Add(new Paragraph("\n"));

        var table = new PdfPTable(5) { WidthPercentage = 100 };
        table.AddCell("Worker");
        table.AddCell("Machine");
        table.AddCell("Date");
        table.AddCell("Quantity");
        table.AddCell("Time Spent");

        foreach (var record in records)
        {
            table.AddCell(record.WorkerName);
            table.AddCell(record.MachineType);
            table.AddCell(record.ProductionDate.ToShortDateString());
            table.AddCell(record.Quantity.ToString());
            table.AddCell(record.TimeSpent.ToString());
        }

        doc.Add(table);
        doc.Close();
    }
}
