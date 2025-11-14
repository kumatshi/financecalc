using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }  
        public string Login { get; set; }  
        public string PasswordHash { get; set; } 
    }




    public class WpfApp9Context : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=wpfapp9.db");
        }
    }
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int WarehouseId { get; set; }

        public Warehouse Warehouse { get; set; }
    }

    public class Warehouse
    {
        public int WarehouseId { get; set; }
        public string Location { get; set; }

        public ICollection<Product> Products { get; set; }
    }

}
