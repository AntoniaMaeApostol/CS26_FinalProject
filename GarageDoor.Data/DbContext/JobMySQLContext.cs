using GarageDoor.Business.Interfaces;
using GarageDoor.Data.Helper;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Data.DbContext
{
    public class JobMySQLContext : IJobRepository
    {
        private readonly DbSession _db;

        public JobMySQLContext(DbSession db) => _db = Guard.NotNull(db, nameof(db));

        public Job? GetById(int jobId) => _db.Jobs.FirstOrDefault(j => j.JobId == jobId);

        public IReadOnlyList<Job> GetAll() => _db.Jobs.ToList();

        public void Add(Job job) => _db.SaveJob(job);

        public void Update(Job job) => _db.SaveJob(job);
    }
}
