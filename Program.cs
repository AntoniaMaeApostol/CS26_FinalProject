using GarageDoor.Data.Connections;
using System.Configuration;
using System.Text.RegularExpressions;

namespace Garage_Door_Services
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();


            string stage = "reading the connection string";
            try
            {
                string connectionString =
                    Environment.GetEnvironmentVariable("GARAGEDOOR_DB")
                    ?? ConfigurationManager.ConnectionStrings["GarageDoorDb"]?.ConnectionString
                    ?? throw new InvalidOperationException("Connection string 'GarageDoorDb' was not found in App.config.");

                stage = "connecting to MySQL";
                var database = new DatabaseConnection(connectionString);
                string safe = Regex.Replace(connectionString, "(Pwd|Password)=[^;]*", "$1=***", RegexOptions.IgnoreCase);   // hides the password
                try
                {
                    using var conn = database.GetConnection();
                    conn.Open();
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        $"{ex.GetType().Name}: {ex.Message}\n\nSettings used:\n{safe}", ex);
                }

                stage = "loading the data (AppServices.Initialize)";
                AppServices.Initialize(database);

                stage = "opening the login form";

                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed while: {stage}\n\n{ex.GetType().Name}: {ex.Message}\n\nInner: {ex.InnerException?.Message}",
                                "Startup error");
            }
        }

        }
    }
