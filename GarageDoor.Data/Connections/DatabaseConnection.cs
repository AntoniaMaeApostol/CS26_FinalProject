using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Data.Connections
{
    public class DatabaseConnection
    {
        private readonly string _connectionString;

        public DatabaseConnection(string connectionString)
        {
            _connectionString = connectionString;
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        public MySqlConnection OpenConnection()
        {
            var connection = GetConnection();
            connection.Open();
            return connection;
        }

        public bool TestConnection(out string error)
        {
            try
            {
                using var connection = OpenConnection();
                connection.Open();
                error = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                error = string.Empty;
                return false;
            }
        }
    }
}
