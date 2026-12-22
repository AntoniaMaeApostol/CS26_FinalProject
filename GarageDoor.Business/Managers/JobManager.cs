using GarageDoor.Business.Interfaces;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using GarageDoor.Business.Security;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers 
{
    public class JobManager
    {
        private readonly IJobRepository _repo;
        private readonly ICustomerRepository _customers;
        private readonly IUserRepository _users;
        private readonly Authorizer _auth;

        public JobManager(IJobRepository repo, ICustomerRepository customers, IUserRepository users, Authorizer auth)
        {
            _repo = Guard.NotNull(repo, nameof(repo));
            _customers = Guard.NotNull(customers, nameof(customers));
            _users = Guard.NotNull(users, nameof(users));
            _auth = Guard.NotNull(auth, nameof(auth));
        }

        public Job CreateJob(int actingUserId, int customerId, JobDescription description, AdSource adSource,
                             string companyName = "", string notes = "")
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Customer customer = _customers.GetRequired(customerId);

            var job = new Job(customer, description, adSource, actor, companyName, notes);
            _repo.Add(job);
            return job;
        }

        public void UpdateJob(int actingUserId, int jobId, string companyName, DateTime jobDate,
                              JobDescription description, AdSource adSource, string notes)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.SetJobDetails(companyName, jobDate, description, adSource, notes, actor);
            _repo.Update(job);
        }

        // updates the customer of this job and records each changed field in the job's history
        // (CustomerManager.UpdateCustomer stays for the customer-only screens, where there is no job history)
        public void UpdateJobCustomer(int actingUserId, int jobId, string customerName, string phoneNumber,
                                      string address, string city, string state, string zipCode, string country,
                                      string email, string phone2)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.UpdateCustomerDetails(customerName, phoneNumber, address, city, state, zipCode, country, email, phone2, actor);
            _customers.Update(job.Customer);      // the customer row first,
            _repo.Update(job);                    // then the job (this also saves the new history entries)
        }

        // staff, or a technician for their own job (start/complete only)
        public void UpdateJobStatus(int actingUserId, int jobId, JobStatus status)
        {
            User actor = _auth.Require(actingUserId);
            Job job = _repo.GetRequired(jobId);

            if (actor.Role == Role.Technician)
            {
                if (job.AssignedTech?.UserId != actor.UserId)
                    throw new UnauthorizedAccessException("This job is not assigned to you.");
                if (status != JobStatus.InProgress && status != JobStatus.Closed)
                    throw new UnauthorizedAccessException("Technicians can only start or complete a job.");
            }

            job.UpdateJobStatus(status, actor);
            _repo.Update(job);
        }

        public void AssignTech(int actingUserId, int jobId, int technicianId)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Assign(_repo.GetRequired(jobId), technicianId, actor);
        }

        public void ChangeTech(int actingUserId, int jobId, int technicianId)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            if (job.AssignedTech is null)
                throw new InvalidOperationException("The job has no technician to change. Use AssignTech.");
            Assign(job, technicianId, actor);
        }

        public void CancelJob(int actingUserId, int jobId, string reason)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.Cancel(reason, actor);
            _repo.Update(job);
        }

        // staff, or the assigned technician
        public Job GetJob(int actingUserId, int jobId)
        {
            User actor = _auth.Require(actingUserId);
            Job job = _repo.GetRequired(jobId);
            if (actor.Role == Role.Technician && job.AssignedTech?.UserId != actor.UserId)
                throw new UnauthorizedAccessException("This job is not assigned to you.");
            return job;
        }

        // Newest first by the date the job was CREATED (not the job date).
        // Pass the last job you already show as 'after' to get the next, older ones (no duplicates, even if new jobs were added meanwhile).
        public IReadOnlyList<Job> GetJobsNewestFirst(int actingUserId, int take, Job? after = null)
        {
            _auth.Require(actingUserId, Authorizer.Staff);

            IEnumerable<Job> query = _repo.GetAll()
                .OrderByDescending(j => j.Audit.CreatedAt).ThenByDescending(j => j.JobId);

            if (after is not null)
                query = query.Where(j => j.Audit.CreatedAt < after.Audit.CreatedAt ||
                                         (j.Audit.CreatedAt == after.Audit.CreatedAt && j.JobId < after.JobId));

            return query.Take(take).ToList();
        }

        public IReadOnlyList<Job> SearchJobs(int actingUserId, JobStatus? status = null, int? customerId = null,
                                             int? technicianId = null)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            IEnumerable<Job> query = _repo.GetAll();
            if (status.HasValue) query = query.Where(j => j.JobStatus == status.Value);
            if (customerId.HasValue) query = query.Where(j => j.Customer.CustomerId == customerId.Value);
            if (technicianId.HasValue) query = query.Where(j => j.AssignedTech?.UserId == technicianId.Value);
            return query.OrderByDescending(j => j.JobDate).ToList();
        }

        public IReadOnlyList<JobActivityLog> GetActivityHistory(int actingUserId, int jobId)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            return _repo.GetRequired(jobId).GetActivityHistory();
        }

        private void Assign(Job job, int technicianId, User actor)
        {
            Technician tech = _users.GetRequiredTechnician(technicianId);
            job.SetAssignedTech(tech, actor);
            _repo.Update(job);
        }

        public void DeleteJob(int actingUserId, int jobId)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.EnsureCanBeDeleted();
            _repo.Delete(job);
        }
    }
    }

