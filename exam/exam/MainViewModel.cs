using exam;
using System.Collections.ObjectModel;
using System.Linq;

public class MainViewModel
{
    private readonly DatabaseHelper dbHelper = new DatabaseHelper();

    public ObservableCollection<Worker> Workers { get; set; }
    public ObservableCollection<Machine> Machines { get; set; }
    public ObservableCollection<ProductionRecord> ProductionRecords { get; set; }

    public MainViewModel()
    {
        Workers = new ObservableCollection<Worker>();
        Machines = new ObservableCollection<Machine>();
        ProductionRecords = new ObservableCollection<ProductionRecord>();
        LoadData();
    }

    private void LoadData()
    {
        Workers.Clear();
        var workers = dbHelper.ExecuteQuery("SELECT * FROM Workers", reader => new Worker
        {
            WorkerID = reader.GetInt32(0),
            FullName = reader.GetString(1),
            Position = reader.GetString(2),
            HireDate = reader.GetDateTime(3)
        });
        foreach (var worker in workers)
            Workers.Add(worker);

        Machines.Clear();
        var machines = dbHelper.ExecuteQuery("SELECT * FROM Machines", reader => new Machine
        {
            MachineID = reader.GetInt32(0),
            Type = reader.GetString(1),
            Status = reader.GetString(2)
        });
        foreach (var machine in machines)
            Machines.Add(machine);

        ProductionRecords.Clear();
        var records = dbHelper.ExecuteQuery("SELECT * FROM ProductionRecords", reader => new ProductionRecord
        {
            RecordID = reader.GetInt32(0),
            WorkerID = reader.GetInt32(1),
            MachineID = reader.GetInt32(2),
            ProductionDate = reader.GetDateTime(3),
            Quantity = reader.GetInt32(4),
            HoursWorked = reader.GetDouble(5)
        });
        foreach (var record in records)
            ProductionRecords.Add(record);
    }

    public void ExportReportToPdf(int month, int year)
    {
        var reportData = ProductionRecords
            .Where(r => r.ProductionDate.Month == month && r.ProductionDate.Year == year)
            .GroupBy(r => new { r.WorkerID, r.MachineID })
            .Select(g => new
            {
                WorkerName = Workers.First(w => w.WorkerID == g.Key.WorkerID).FullName,
                MachineType = Machines.First(m => m.MachineID == g.Key.MachineID).Type,
                TotalQuantity = g.Sum(r => r.Quantity),
                TotalHours = g.Sum(r => r.HoursWorked)
            });

        using (var document = new PdfSharp.Pdf.PdfDocument())
        {
            var page = document.AddPage();
            var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page);
            var font = new PdfSharp.Drawing.XFont("Arial", 12);

            int y = 20;
            gfx.DrawString("Production Report", font, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XRect(0, y, page.Width, page.Height), PdfSharp.Drawing.XStringFormats.TopCenter);
            y += 40;

            foreach (var data in reportData)
            {
                gfx.DrawString($"Worker: {data.WorkerName}, Machine: {data.MachineType}, Quantity: {data.TotalQuantity}, Hours: {data.TotalHours}",
                               font, PdfSharp.Drawing.XBrushes.Black, new PdfSharp.Drawing.XPoint(20, y));
                y += 20;
            }

            document.Save("ProductionReport.pdf");
        }
    }
}
