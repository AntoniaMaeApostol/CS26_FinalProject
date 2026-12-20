using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Data.Configuration
{
    public class DatabaseSettings
    {
        public string ConnectionString { get; }

        public DatabaseSettings(string connectionString)
        {
            ConnectionString = connectionString;
        }
    }
}
