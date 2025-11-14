using System.Windows;

namespace Gazprom
{
    public partial class App : Application
    {
        public static DatabaseHelper DbHelper;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Укажите свои параметры подключения
            string connectionString = "Host=localhost;Database=gazprom_mezhregiongaz;Username=postgres;Password=password";
            DbHelper = new DatabaseHelper(connectionString);
        }
    }
}
