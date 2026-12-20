using GarageDoor.Data.Connections;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using GarageDoor.Data.Helper;

namespace GarageDoor.Data.Helper
{
    public class DbSession
    {
        private readonly DatabaseConnection _connection;
        internal List<User> Users { get; } = new();
        internal List<Customer> Customers { get; } = new();
        internal List<Job> Jobs { get; } = new();

        public DbSession(DatabaseConnection connection)
        {
            _connection = connection
                ?? throw new ArgumentNullException(nameof(connection));

            Load();
        }

        //throws away the in memory and loads all again in mysql
        //objects called before the call are out of date afterwards

        public void Reload()
        {
            Users.Clear();

            using var conn = _connection.OpenConnection();
            LoadUsers(conn);
            LoadCustomers(conn);
        }

        //loading
        private void Load()
        {
            using var conn = _connection.OpenConnection();
            LoadUsers(conn);
            LoadCustomers(conn);
        }

        //==============USERS============================
        private void LoadUsers(MySqlConnection conn)
        {
            using var cmd = new MySqlCommand("SELECT * FROM tblusers ORDER BY userID", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                User user;
                switch (EnumVal<Role>(r, "userRole"))
                {
                    case Role.Admin: user = new Admin(); break;
                    case Role.Agent: user = new Agent(); break;
                    default:
                        user = new Technician
                        {
                            Availability = EnumVal<Availability>(r, "availability"),
                            TechColor = Str(r, "techColor")
                        };
                        break;
                }

                user.UserId = Int(r, "userID");
                user.FullName = Str(r, "fullName");
                user.Email = Str(r, "email");
                user.PhoneNum = Str(r, "phoneNum");
                user.Username = Str(r, "username");
                user.PasswordHash = Str(r, "passwordHash");
                user.AccountStatus = EnumVal<AccountStatus>(r, "accountStatus");
                user.CreatedAt = Date(r, "createdAt");
                Users.Add(user);
            }
        }

        internal void SaveUser(User user)
        {
            using var conn = _connection.OpenConnection();
            var tech = user as Technician;
            var args = new (string, object?)[]
            {
            ("@name", user.FullName), ("@email", user.Email), ("@phone", user.PhoneNum),
            ("@hash", user.PasswordHash), ("@status", user.AccountStatus.ToString()),
            ("@avail", tech?.Availability.ToString()), ("@color", tech?.TechColor)
            };

            if (user.UserId == 0)
            {
                user.UserId = (int)Exec(conn, null,
                    "INSERT INTO tblusers (fullName,email,phoneNum,username,passwordHash,accountStatus,createdAt,userRole,availability,techColor) " +
                    "VALUES (@name,@email,@phone,@username,@hash,@status,@created,@role,@avail,@color)",
                    args.Concat(new (string, object?)[]
                    {
                    ("@username", user.Username), ("@created", user.CreatedAt), ("@role", user.Role.ToString())
                    }).ToArray());
                Users.Add(user);
            }
            else
            {
                Exec(conn, null,
                    "UPDATE tblusers SET fullName=@name, email=@email, phoneNum=@phone, passwordHash=@hash, " +
                    "accountStatus=@status, availability=@avail, techColor=@color WHERE userID=@id",
                    args.Append(("@id", (object?)user.UserId)).ToArray());
            }
        }

        //================CUSTOMERS=========================
        private void LoadCustomers(MySqlConnection conn)
        {
            using var cmd = new MySqlCommand("SELECT * FROM tblcustomers ORDER BY customerID", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                Customers.Add(new Customer
                {
                    CustomerId = Int(r, "customerID"),
                    CustomerName = Str(r, "customerName"),
                    PhoneNumber = Str(r, "phoneNumber"),
                    Phone2 = Str(r, "phone2"),
                    Email = Str(r, "email"),
                    Address = Str(r, "address"),
                    City = Str(r, "city"),
                    State = Str(r, "state"),
                    ZipCode = Str(r, "zipCode"),
                    Country = Str(r, "country"),
                    CrossStreet = Str(r, "crossStreet")
                });
            }
        }

        internal void SaveCustomer(Customer c)
        {
            using var conn = _connection.OpenConnection();
            c.CustomerId = Upsert(conn, null, c.CustomerId,
                "INSERT INTO tblcustomers (customerName,phoneNumber,phone2,email,address,city,state,zipCode,country,crossStreet) " +
                "VALUES (@name,@phone,@phone2,@email,@address,@city,@state,@zip,@country,@cross)",
                "UPDATE tblcustomers SET customerName=@name, phoneNumber=@phone, phone2=@phone2, email=@email, address=@address, " +
                "city=@city, state=@state, zipCode=@zip, country=@country, crossStreet=@cross WHERE customerID=@id",
                ("@name", c.CustomerName), ("@phone", c.PhoneNumber), ("@phone2", c.Phone2), ("@email", c.Email),
                ("@address", c.Address), ("@city", c.City), ("@state", c.State), ("@zip", c.ZipCode),
                ("@country", c.Country), ("@cross", c.CrossStreet));

            if (!Customers.Contains(c)) Customers.Add(c);
        }

        internal void DeleteCustomer(Customer c)
        {
            using var conn = _connection.OpenConnection();
            Exec(conn, null, "DELETE FROM tblcustomers WHERE customerID=@id", ("@id", c.CustomerId));
            Customers.Remove(c);
        }

        //================JOBS=========================

        private void LoadJobs(MySqlConnection conn)
        {
            // 1) read every child table first (one query each), grouped by job
            var billings = ReadAll(conn, "SELECT * FROM tbljobbilling", r => new JobBilling
            {
                BillingId = Int(r, "billingID"),
                LaborCost = Dec(r, "laborCost"),
                PartsCost = Dec(r, "partsCost"),
                AdditionalCharges = Dec(r, "additionalCharges"),
                TotalPaid = Dec(r, "totalPaid")
            }).ToDictionary(x => x.JobId, x => x.Item);

            var audits = ReadAll(conn, "SELECT * FROM tbljobaudit", r => new JobAudit
            {
                AuditId = Int(r, "auditID"),
                CreatedBy = UserById(Int(r, "createdByID")),
                CreatedAt = Date(r, "createdAt"),
                LastUpdatedBy = UserById(Int(r, "lastUpdatedByID")),
                LastUpdatedAt = Date(r, "lastUpdatedAt")
            }).ToDictionary(x => x.JobId, x => x.Item);

            var prefs = ReadAll(conn, "SELECT * FROM tblnotifpref", r => new NotificationPreference
            {
                NotifId = Int(r, "notifID"),
                SmsEnabled = Bool(r, "smsEnabled"),
                EmailEnabled = Bool(r, "emailEnabled")
            }).ToDictionary(x => x.JobId, x => x.Item);

            var invoices = ReadAll(conn, "SELECT * FROM tblinvoices", r => new Invoice
            {
                InvoiceId = Int(r, "invoiceID"),
                InvoiceNumber = Str(r, "invoiceNumber"),
                InvoiceDate = Date(r, "invoiceDate"),
                DueDate = Date(r, "dueDate"),
                InvoiceStatus = EnumVal<InvoiceStatus>(r, "invoiceStatus")
            }).ToDictionary(x => x.JobId, x => x.Item);

            var cancellations = ReadAll(conn, "SELECT * FROM tblcancellations", r => new JobCancellation
            {
                CancellationId = Int(r, "cancellationID"),
                CancellationDate = Date(r, "cancellationDate"),
                CancellationReason = Str(r, "cancellationReason"),
                CancelledBy = UserById(Int(r, "cancelledByID"))
            }).ToDictionary(x => x.JobId, x => x.Item);

            var appointments = ReadAll(conn, "SELECT * FROM tblappointments ORDER BY appointmentID", r => new Appointment
            {
                AppointmentId = Int(r, "appointmentID"),
                AppointmentDate = Date(r, "appointmentDate"),
                StartTime = Time(r, "startTime"),
                EndTime = Time(r, "endTime"),
                IsCancelled = Bool(r, "isCancelled")
            }).ToLookup(x => x.JobId, x => x.Item);

            var payments = ReadAll(conn, "SELECT * FROM tblpayments ORDER BY paymentID", r => new PaymentRecord
            {
                PaymentId = Int(r, "paymentID"),
                PaymentDate = Date(r, "paymentDate"),
                AmountPaid = Dec(r, "amountPaid"),
                PaymentMethod = EnumVal<PaymentMethod>(r, "paymentMethod"),
                PaymentStatus = EnumVal<PaymentStatus>(r, "paymentStatus"),
                ReferenceNumber = Str(r, "referenceNumber"),
                PaymentNotes = Str(r, "paymentNotes")
            }).ToLookup(x => x.JobId, x => x.Item);

            var logs = ReadAll(conn, "SELECT * FROM tblactivitylogs ORDER BY logID", r => new JobActivityLog
            {
                LogId = Int(r, "logID"),
                ActionType = Str(r, "actionType"),
                ActionDescription = Str(r, "actionDescription"),
                ActionDateTime = Date(r, "actionDateTime"),
                PreviousValue = Str(r, "previousValue"),
                NewValue = Str(r, "newValue"),
                PerformedBy = UserById(Int(r, "performedByID"))
            }).ToLookup(x => x.JobId, x => x.Item);

            // 2) read the jobs and connect everything together
            using var cmd = new MySqlCommand("SELECT * FROM tbljobs ORDER BY jobID", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = Int(reader, "jobID");
                var job = new Job
                {
                    JobId = id,
                    CompanyName = Str(reader, "companyName"),
                    JobDate = Date(reader, "jobDate"),
                    JobDescription = EnumVal<JobDescription>(reader, "jobDescription"),
                    JobNotes = Str(reader, "jobNotes"),
                    JobStatus = EnumVal<JobStatus>(reader, "jobStatus"),
                    AdSource = EnumVal<AdSource>(reader, "adSource"),
                    Customer = Customers.First(c => c.CustomerId == Int(reader, "customerID")),
                    Billing = billings[id],
                    Audit = audits[id],
                    NotificationPreference = prefs[id]
                };

                job.Customer.AddJob(job);

                int? techId = IntN(reader, "assignedTechID");
                if (techId.HasValue)
                {
                    var tech = (Technician)UserById(techId.Value);
                    job.AssignedTech = tech;
                    tech.AssignJob(job);
                }

                if (invoices.TryGetValue(id, out var invoice)) { invoice.Job = job; job.Invoice = invoice; }
                if (cancellations.TryGetValue(id, out var cancellation)) job.Cancellation = cancellation;

                job.RestoreChildren(appointments[id], payments[id], logs[id]);
                Jobs.Add(job);
            }
        }

        internal void SaveJob(Job job)
        {
            using var conn = _connection.OpenConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                job.JobId = Upsert(conn, tx, job.JobId,
                    "INSERT INTO tbljobs (customerID,companyName,jobDate,jobDescription,jobNotes,jobStatus,adSource,assignedTechID) " +
                    "VALUES (@cust,@company,@date,@desc,@notes,@status,@ad,@tech)",
                    "UPDATE tbljobs SET customerID=@cust, companyName=@company, jobDate=@date, jobDescription=@desc, " +
                    "jobNotes=@notes, jobStatus=@status, adSource=@ad, assignedTechID=@tech WHERE jobID=@id",
                    ("@cust", job.Customer.CustomerId), ("@company", job.CompanyName), ("@date", job.JobDate),
                    ("@desc", job.JobDescription.ToString()), ("@notes", job.JobNotes),
                    ("@status", job.JobStatus.ToString()), ("@ad", job.AdSource.ToString()),
                    ("@tech", job.AssignedTech?.UserId));

                int jid = job.JobId;

                var b = job.Billing;
                b.BillingId = Upsert(conn, tx, b.BillingId,
                    "INSERT INTO tbljobbilling (jobID,laborCost,partsCost,additionalCharges,totalPaid) VALUES (@job,@labor,@parts,@extra,@paid)",
                    "UPDATE tbljobbilling SET jobID=@job, laborCost=@labor, partsCost=@parts, additionalCharges=@extra, totalPaid=@paid WHERE billingID=@id",
                    ("@job", jid), ("@labor", b.LaborCost), ("@parts", b.PartsCost),
                    ("@extra", b.AdditionalCharges), ("@paid", b.TotalPaid));

                var a = job.Audit;
                a.AuditId = Upsert(conn, tx, a.AuditId,
                    "INSERT INTO tbljobaudit (jobID,createdByID,createdAt,lastUpdatedByID,lastUpdatedAt) VALUES (@job,@by,@created,@upby,@upat)",
                    "UPDATE tbljobaudit SET jobID=@job, createdByID=@by, createdAt=@created, lastUpdatedByID=@upby, lastUpdatedAt=@upat WHERE auditID=@id",
                    ("@job", jid), ("@by", a.CreatedBy.UserId), ("@created", a.CreatedAt),
                    ("@upby", a.LastUpdatedBy.UserId), ("@upat", a.LastUpdatedAt));

                var n = job.NotificationPreference;
                n.NotifId = Upsert(conn, tx, n.NotifId,
                    "INSERT INTO tblnotifpref (jobID,smsEnabled,emailEnabled) VALUES (@job,@sms,@email)",
                    "UPDATE tblnotifpref SET jobID=@job, smsEnabled=@sms, emailEnabled=@email WHERE notifID=@id",
                    ("@job", jid), ("@sms", n.SmsEnabled), ("@email", n.EmailEnabled));

                if (job.Invoice is { } inv)
                    inv.InvoiceId = Upsert(conn, tx, inv.InvoiceId,
                        "INSERT INTO tblinvoices (jobID,invoiceNumber,invoiceDate,dueDate,invoiceStatus) VALUES (@job,@num,@date,@due,@status)",
                        "UPDATE tblinvoices SET jobID=@job, invoiceNumber=@num, invoiceDate=@date, dueDate=@due, invoiceStatus=@status WHERE invoiceID=@id",
                        ("@job", jid), ("@num", inv.InvoiceNumber), ("@date", inv.InvoiceDate),
                        ("@due", inv.DueDate), ("@status", inv.InvoiceStatus.ToString()));

                if (job.Cancellation is { } can)
                    can.CancellationId = Upsert(conn, tx, can.CancellationId,
                        "INSERT INTO tblcancellations (jobID,cancellationDate,cancellationReason,cancelledByID) VALUES (@job,@date,@reason,@by)",
                        "UPDATE tblcancellations SET jobID=@job, cancellationDate=@date, cancellationReason=@reason, cancelledByID=@by WHERE cancellationID=@id",
                        ("@job", jid), ("@date", can.CancellationDate), ("@reason", can.CancellationReason),
                        ("@by", can.CancelledBy.UserId));

                foreach (var ap in job.Appointments)
                    ap.AppointmentId = Upsert(conn, tx, ap.AppointmentId,
                        "INSERT INTO tblappointments (jobID,appointmentDate,startTime,endTime,isCancelled) VALUES (@job,@date,@start,@end,@cancelled)",
                        "UPDATE tblappointments SET jobID=@job, appointmentDate=@date, startTime=@start, endTime=@end, isCancelled=@cancelled WHERE appointmentID=@id",
                        ("@job", jid), ("@date", ap.AppointmentDate), ("@start", ap.StartTime),
                        ("@end", ap.EndTime), ("@cancelled", ap.IsCancelled));

                foreach (var p in job.PaymentRecords)
                    p.PaymentId = Upsert(conn, tx, p.PaymentId,
                        "INSERT INTO tblpayments (jobID,paymentDate,amountPaid,paymentMethod,paymentStatus,referenceNumber,paymentNotes) " +
                        "VALUES (@job,@date,@amount,@method,@status,@ref,@notes)",
                        "UPDATE tblpayments SET jobID=@job, paymentDate=@date, amountPaid=@amount, paymentMethod=@method, " +
                        "paymentStatus=@status, referenceNumber=@ref, paymentNotes=@notes WHERE paymentID=@id",
                        ("@job", jid), ("@date", p.PaymentDate), ("@amount", p.AmountPaid),
                        ("@method", p.PaymentMethod.ToString()), ("@status", p.PaymentStatus.ToString()),
                        ("@ref", p.ReferenceNumber), ("@notes", p.PaymentNotes));

                // activity logs are never edited, so only the new ones are inserted
                foreach (var log in job.GetActivityHistory().Where(l => l.LogId == 0))
                    log.LogId = (int)Exec(conn, tx,
                        "INSERT INTO tblactivitylogs (jobID,actionType,actionDescription,actionDateTime,previousValue,newValue,performedByID) " +
                        "VALUES (@job,@type,@desc,@when,@prev,@new,@by)",
                        ("@job", jid), ("@type", log.ActionType), ("@desc", log.ActionDescription),
                        ("@when", log.ActionDateTime), ("@prev", log.PreviousValue), ("@new", log.NewValue),
                        ("@by", log.PerformedBy.UserId));

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }

            if (!Jobs.Contains(job)) Jobs.Add(job);
        }


        //==========================HELPERS=======================
        private User UserById(int id) => Users.First(u => u.UserId == id);

        // runs a command with named parameters and returns the new auto-increment id (for INSERTs)
        private static long Exec(MySqlConnection conn, MySqlTransaction? tx, string sql, params (string Name, object? Value)[] args)
        {
            using var cmd = new MySqlCommand(sql, conn, tx);
            foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            cmd.ExecuteNonQuery();
            return cmd.LastInsertedId;
        }

        // INSERT when the object has no id yet, otherwise UPDATE; returns the id
        private static int Upsert(MySqlConnection conn, MySqlTransaction? tx, int id, string insertSql, string updateSql,
                                  params (string Name, object? Value)[] args)
        {
            if (id == 0) return (int)Exec(conn, tx, insertSql, args);
            Exec(conn, tx, updateSql, args.Append(("@id", (object?)id)).ToArray());
            return id;
        }

        // reads every row of a child table; each row must have a jobID column
        private static List<(int JobId, T Item)> ReadAll<T>(MySqlConnection conn, string sql, Func<MySqlDataReader, T> map)
        {
            var list = new List<(int JobId, T Item)>();
            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add((Int(r, "jobID"), map(r)));
            return list;
        }

        private static string Str(MySqlDataReader r, string col) => Convert.ToString(r[col]) ?? string.Empty;
        private static int Int(MySqlDataReader r, string col) => Convert.ToInt32(r[col]);
        private static int? IntN(MySqlDataReader r, string col) => r[col] is DBNull ? null : Convert.ToInt32(r[col]);
        private static decimal Dec(MySqlDataReader r, string col) => Convert.ToDecimal(r[col]);
        private static DateTime Date(MySqlDataReader r, string col) => Convert.ToDateTime(r[col]);
        private static bool Bool(MySqlDataReader r, string col) => Convert.ToBoolean(r[col]);
        private static TimeSpan Time(MySqlDataReader r, string col) => (TimeSpan)r[col];
        private static T EnumVal<T>(MySqlDataReader r, string col) where T : struct => Enum.Parse<T>(Str(r, col));

    }

}

