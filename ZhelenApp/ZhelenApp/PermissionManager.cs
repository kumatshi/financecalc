using System.Collections.Generic;
using System.Data.SQLite;

namespace ZhelenApp
{
    public class PermissionManager
    {
        public List<string> Permissions { get; private set; }

        public PermissionManager()
        {
            Permissions = new List<string>();
        }

        public void LoadPermissions(int userId)
        {
            Permissions.Clear();

            var query = "SELECT command FROM permissions WHERE user_id = @UserId";
            using (var connection = new DatabaseHelper().GetConnection())
            {
                connection.Open();
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Permissions.Add(reader["command"].ToString());
                        }
                    }
                }
            }
        }

        public bool CanExecute(string command)
        {
            return Permissions.Contains(command);
        }
    }
}
