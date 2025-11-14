namespace exam;
public class DatabaseInitializer
{
    private readonly DatabaseHelper dbHelper = new DatabaseHelper();

    public void InitializeDatabase()
    {
        dbHelper.ExecuteNonQuery(@"
            CREATE TABLE IF NOT EXISTS Workers (
                WorkerID INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL,
                Position TEXT,
                HireDate DATE
            );
        ");

        dbHelper.ExecuteNonQuery(@"
            CREATE TABLE IF NOT EXISTS Machines (
                MachineID INTEGER PRIMARY KEY AUTOINCREMENT,
                Type TEXT NOT NULL,
                Status TEXT CHECK(Status IN ('Active', 'UnderMaintenance', 'OutOfService')) NOT NULL
            );
        ");

        dbHelper.ExecuteNonQuery(@"
            CREATE TABLE IF NOT EXISTS ProductionRecords (
                RecordID INTEGER PRIMARY KEY AUTOINCREMENT,
                WorkerID INTEGER NOT NULL,
                MachineID INTEGER NOT NULL,
                ProductionDate DATE NOT NULL,
                Quantity INTEGER NOT NULL,
                HoursWorked REAL NOT NULL,
                FOREIGN KEY (WorkerID) REFERENCES Workers(WorkerID),
                FOREIGN KEY (MachineID) REFERENCES Machines(MachineID)
            );
        ");
    }

    public void InsertTestData()
    {
        dbHelper.ExecuteNonQuery(@"
            INSERT INTO Workers (FullName, Position, HireDate) 
            VALUES 
                ('Айнур', 'Оператор', '2025-01-01'),
                ('Руслан', 'Технолог', '2025-06-01');
        ");

        dbHelper.ExecuteNonQuery(@"
            INSERT INTO Machines (Type, Status) 
            VALUES 
                ('CNC Machine', 'Active'),
                ('Welding Machine', 'UnderMaintenance');
        ");

        dbHelper.ExecuteNonQuery(@"
            INSERT INTO ProductionRecords (WorkerID, MachineID, ProductionDate, Quantity, HoursWorked) 
            VALUES 
                (1, 1, '2023-11-01', 100, 8.0),
                (1, 2, '2023-11-02', 50, 4.0),
                (2, 1, '2023-11-03', 120, 9.0);
        ");
    }
}

