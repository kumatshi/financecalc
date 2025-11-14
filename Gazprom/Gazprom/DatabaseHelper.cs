using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using Dapper;

namespace Gazprom
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        
        public IEnumerable<T> ExecuteQuery<T>(string query, object parameters = null)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                return connection.Query<T>(query, parameters);
            }
        }

        
        public int ExecuteCommand(string command, object parameters = null)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                return connection.Execute(command, parameters);
            }
        }

        internal void SaveUser(global::User user)
        {
            throw new NotImplementedException();
        }

    }
}
