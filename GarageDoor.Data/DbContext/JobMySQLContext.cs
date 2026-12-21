using System;
using System.Collections.Generic;
using System.Text;
using GarageDoor.Business.Interfaces;
using GarageDoor.Data.Helper;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;

namespace GarageDoor.Data.DbContext
{
    public class JobMySQLContext : IJobRepository
    {
        private readonly DbSession _db;

        public JobMySQLContext(DbSession db)
        {
            _db = Guard.NotNull(db, nameof(db));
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
    }
}

