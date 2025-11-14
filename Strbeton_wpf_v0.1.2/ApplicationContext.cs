using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strbeton_wpf_v0._1._2
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Auth> Auths { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=company.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Добавление тестовых данных с названиями на русском
            modelBuilder.Entity<Position>().HasData(
                new Position { Id = 1, Name = "Менеджер", Salary = 60000 },
                new Position { Id = 2, Name = "Инженер", Salary = 50000 },
                new Position { Id = 3, Name = "Техник", Salary = 40000 },
                new Position { Id = 4, Name = "Кадровик", Salary = 45000 },
                new Position { Id = 5, Name = "Бухгалтер", Salary = 55000 }
            );

            modelBuilder.Entity<Auth>().HasData(
                new Auth { Id = 1, Login = "grozni_tapok", Password = "12345" },
                new Auth { Id = 2, Login = "super_kot", Password = "meow123" },
                new Auth { Id = 3, Login = "king_kong", Password = "banana" },
                new Auth { Id = 4, Login = "smart_fox", Password = "fox123" },
                new Auth { Id = 5, Login = "crazy_monkey", Password = "nuts456" },
                new Auth { Id = 6, Login = "brave_rabbit", Password = "hop123" },
                new Auth { Id = 7, Login = "sleepy_owl", Password = "hoot456" },
                new Auth { Id = 8, Login = "happy_panda", Password = "bamboo789" },
                new Auth { Id = 9, Login = "silent_tiger", Password = "roar000" },
                new Auth { Id = 10, Login = "lazy_snail", Password = "slow999" },
                new Auth { Id = 11, Login = "admin", Password = "admin" }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, FullName = "Иван Иванов", PhoneNumber = "89000000001", PositionId = 1, AuthId = 1 },
                new Employee { Id = 2, FullName = "Петр Петров", PhoneNumber = "89000000002", PositionId = 2, AuthId = 2 },
                new Employee { Id = 3, FullName = "Сергей Сергеев", PhoneNumber = "89000000003", PositionId = 3, AuthId = 3 },
                new Employee { Id = 4, FullName = "Николай Николаев", PhoneNumber = "89000000004", PositionId = 4, AuthId = 4 },
                new Employee { Id = 5, FullName = "Дмитрий Дмитриев", PhoneNumber = "89000000005", PositionId = 5, AuthId = 5 },
                new Employee { Id = 6, FullName = "Михаил Михайлов", PhoneNumber = "89000000006", PositionId = 1, AuthId = 6 },
                new Employee { Id = 7, FullName = "Александр Александров", PhoneNumber = "89000000007", PositionId = 2, AuthId = 7 },
                new Employee { Id = 8, FullName = "Игорь Игорев", PhoneNumber = "89000000008", PositionId = 3, AuthId = 8 },
                new Employee { Id = 9, FullName = "Владимир Владимиров", PhoneNumber = "89000000009", PositionId = 4, AuthId = 9 },
                new Employee { Id = 10, FullName = "Роман Романов", PhoneNumber = "89000000010", PositionId = 5, AuthId = 10 },
                new Employee { Id = 11, FullName = "Админ Админов", PhoneNumber = "89999999999", PositionId = 4, AuthId = 11 }
            );
        }
        public void RecreateDatabase()
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }
    }
}
