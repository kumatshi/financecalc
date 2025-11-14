using Microsoft.EntityFrameworkCore;
using RestaurantApp;
using Npgsql.EntityFrameworkCore.PostgreSQL;

namespace RestaurantApp
{
    public class RestaurantContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Username=postgres;Password=password;Database=rest");
        }
    }
}