public class Worker
{
    public int WorkerID { get; set; }
    public string FullName { get; set; }
    public string Position { get; set; }
    public DateTime HireDate { get; set; }
}

public class Machine
{
    public int MachineID { get; set; }
    public string Type { get; set; }
    public string Status { get; set; }
}

public class ProductionRecord
{
    public int RecordID { get; set; }
    public int WorkerID { get; set; }
    public int MachineID { get; set; }
    public DateTime ProductionDate { get; set; }
    public int Quantity { get; set; }
    public double HoursWorked { get; set; }
}
