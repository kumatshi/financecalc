using Gazprom.Models;
using Gazprom.Views;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Org.BouncyCastle.Tls;
namespace Gazprom
{
    public class GazpromContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }

        


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Database=gazprom_mezhregiongaz;Username=postgres;Password=password");
        }
    }

    public partial class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        
    }

}
