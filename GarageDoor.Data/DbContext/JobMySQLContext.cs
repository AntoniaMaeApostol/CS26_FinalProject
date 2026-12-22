using System;
using System.Collections.Generic;
using System.Text;
using GarageDoor.Business.Interfaces;
using GarageDoor.Data.Connections;          // NEW
using GarageDoor.Data.Helper;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using MySqlConnector;                       // NEW

namespace GarageDoor.Data.DbContext
{
    public class JobMySQLContext : IJobRepository
    {
        private readonly DbSession _db;
        private readonly DatabaseConnection _database;   // NEW

        // NEW: the constructor now also receives the DatabaseConnection (needed for the delete)
        public JobMySQLContext(DbSession db, DatabaseConnection database)
        {
            _db = Guard.NotNull(db, nameof(db));
            _database = Guard.NotNull(database, nameof(database));
        }

        public Job? GetById(int jobId)
        {
            return _db.Jobs.FirstOrDefault(j => j.JobId == jobId);
        }

        public IReadOnlyList<Job> GetAll()
        {
            return _db.Jobs.ToList();
        }

        public IReadOnlyList<Job> GetMessageJobs(int skip, int take)
        {
            // Refresh from MySQL before retrieving messages.
            _db.Reload();

            return _db.Jobs
                .OrderByDescending(j => j.Audit.CreatedAt)
                .ThenByDescending(j => j.JobId)
                .Skip(skip)
                .Take(take)
                .ToList();
        }

        public void Add(Job job)
        {
            _db.SaveJob(job);
        }

        public void Update(Job job)
        {
            _db.SaveJob(job);
        }

        // NEW: deletes the job and everything that points to it, then reloads the in-memory data.
        public void Delete(Job job)
        {
            Guard.NotNull(job, nameof(job));
            int jobId = job.JobId;

            using (var connection = _database.OpenConnection())
            {
                // Payments and invoices are money records: they are never deleted here.
                // (Job already checks its payments; the invoice table is not in the Job model, so it is checked here too.)
                using (var check = new MySqlCommand(
                    @"SELECT (SELECT COUNT(*) FROM tblpayments WHERE jobID = @id)
                           + (SELECT COUNT(*) FROM tblinvoices WHERE jobID = @id)", connection))
                {
                    check.Parameters.AddWithValue("@id", jobId);
                    if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                        throw new InvalidOperationException(
                            "This job already has a payment or an invoice, so it can't be deleted. Cancel it instead.");
                }

                // Child tables first: every one of them has a foreign key to tbljobs.
                string[] childTables =
                {
                    "tblactivitylogs", "tblappointments", "tblcancellations",
                    "tbljobaudit", "tbljobbilling", "tblnotifpref"
                };

                // all or nothing: if anything fails before Commit(), the transaction is rolled back
                using var transaction = connection.BeginTransaction();

                foreach (string table in childTables)
                {
                    using var delete = new MySqlCommand(
                        $"DELETE FROM {table} WHERE jobID = @id", connection, transaction);
                    delete.Parameters.AddWithValue("@id", jobId);
                    delete.ExecuteNonQuery();
                }

                using (var deleteJob = new MySqlCommand(
                    "DELETE FROM tbljobs WHERE jobID = @id", connection, transaction))
                {
                    deleteJob.Parameters.AddWithValue("@id", jobId);
                    deleteJob.ExecuteNonQuery();
                }

                transaction.Commit();
            }

            // rebuild the in-memory data so the deleted job disappears from customers, technicians and lists
            _db.Reload();
        }
    }
}