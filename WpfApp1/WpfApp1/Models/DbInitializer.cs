using WpfApp1.Models;
using WpfApp1;
using System.Linq;
using WpfApp1.Helpers;


public static class DbInitializer
{
    public static void Initialize(WpfApp9Context context)
    {
        context.Database.EnsureCreated();

        if (context.Employees.Any())
        {
            return; // База данных уже инициализирована
        }

        var employees = new Employee[]
        {
        new Employee { Name = "Admin", Position = "Administrator", Salary = 50000, Login = "admin", PasswordHash = PasswordHelper.HashPassword("admin123") },
        new Employee { Name = "User", Position = "User", Salary = 30000, Login = "user", PasswordHash = PasswordHelper.HashPassword("user123") }
        };

        foreach (var employee in employees)
        {
            context.Employees.Add(employee);
        }

        context.SaveChanges();
    }


    private static string ComputeSha256Hash(string rawData)
    {
        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(rawData));
            var builder = new System.Text.StringBuilder();
            foreach (var b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
