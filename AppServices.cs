using GarageDoor.Business.Helper;
using GarageDoor.Business.Managers;
using GarageDoor.Business.Security;
using GarageDoor.Data.Connections;
using GarageDoor.Data.DbContext;
using GarageDoor.Data.Helper;
using GarageDoor.Domain.Models;

namespace Garage_Door_Services
{
    public class AppServices
    {
        public static DbSession Session { get; private set; } = null!;
        public static UserManager Users { get; private set; } = null!;
        public static CustomerManager Customers { get; private set; } = null!;
        public static JobManager Jobs { get; private set; } = null!;
        public static TechnicianManager Technicians { get; private set; } = null!;
        public static AppointmentManager Appointments { get; private set; } = null!;
        public static BillingManager Billing { get; private set; } = null!;
        public static NotificationManager Notifications { get; private set; } = null!;
        public static ReportManager Reports { get; private set; } = null!;
        public static DatabaseConnection Database { get; private set; } = null!;

        public static User? CurrentUser { get; set; }                       // set after login
        public static int Me => CurrentUser?.UserId ?? throw new InvalidOperationException("Nobody is signed in.");

        public static void Initialize(DatabaseConnection database)
        {
            Database = database;
            Session = new DbSession(database);                              // loads everything from MySQL
            var userRepo = new UserMySQLContext(Session);
            var customerRepo = new CustomerMySQLContext(Session);
            var jobRepo = new JobMySQLContext(Session, database);
            var auth = new Authorizer(userRepo);

            Users = new UserManager(userRepo, new Pbkdf2PasswordHasher());
            Customers = new CustomerManager(customerRepo, auth);
            Jobs = new JobManager(jobRepo, customerRepo, userRepo, auth);
            Technicians = new TechnicianManager(userRepo, auth);
            Appointments = new AppointmentManager(jobRepo, auth);
            Billing = new BillingManager(jobRepo, auth);
            Notifications = new NotificationManager(jobRepo, new ConsoleNotificationSender(), auth);
            Reports = new ReportManager(jobRepo, userRepo, auth);
        }


    }
}
