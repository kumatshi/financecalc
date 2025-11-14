using System.Data.SQLite;

namespace up
{
    public static class DatabaseHelper
    {
        private const string ConnectionString = "Data Source=database.db";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }
    }
}
