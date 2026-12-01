using System.Configuration;
using GarageDoor.Data.Connections;

namespace Garage_Door_Services
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            string connectionString =
                ConfigurationManager.ConnectionStrings["MySqlConnection"]?.ConnectionString
                ?? throw new InvalidOperationException(
                    "MySqlConnection was not found in App.config.");

            DatabaseConnection databaseConnection =
                new DatabaseConnection(connectionString);

            if (!databaseConnection.TestConnection())
            {
                MessageBox.Show("Database connection failed. Check your MySQL Server and App.config.");
                return;
            }

            MessageBox.Show("Database connected successfully!");

            Application.Run(new Form1());
        }
    }
}