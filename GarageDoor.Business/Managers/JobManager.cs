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

        // ================= the Search tab =================
        // All filters are applied together. Newest first, by the date type that was searched.
        public IReadOnlyList<Job> FindJobs(int actingUserId, JobSearchCriteria criteria)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            Guard.NotNull(criteria, nameof(criteria));

            DateTime? from = criteria.From?.Date;
            DateTime? to = criteria.To?.Date;
            if (from.HasValue && to.HasValue && from.Value > to.Value)
                throw new ArgumentException("The From date cannot be later than the To date.");

            return _repo.GetAll()
                .Where(j => Matches(j, criteria, from, to))
                .OrderByDescending(j => SortDate(j, criteria.DateType))
                .ThenByDescending(j => j.JobId)
                .ToList();
        }

        private static bool Matches(Job j, JobSearchCriteria c, DateTime? from, DateTime? to)
        {
            Customer cu = j.Customer;

            if (c.JobId.HasValue && j.JobId != c.JobId.Value) return false;
            if (c.TechnicianId.HasValue && j.AssignedTech?.UserId != c.TechnicianId.Value) return false;
            if (c.Status.HasValue && j.JobStatus != c.Status.Value) return false;
            if (!ShowMatches(j, c.Show)) return false;

            if (!PhoneHas(cu.PhoneNumber, c.Phone) && !PhoneHas(cu.Phone2, c.Phone)) return false;
            if (!Has(j.CompanyName, c.Company)) return false;
            if (!Has(cu.CustomerName, c.CustomerName)) return false;
            if (!Has(cu.Address, c.Address)) return false;
            if (!Has(cu.City, c.City)) return false;
            if (!Has(cu.ZipCode, c.Zip)) return false;
            if (!Has(cu.Email, c.Email)) return false;

            if (!string.IsNullOrWhiteSpace(c.Item) && !Has(j.JobDescription.ToString(), c.Item) && !Has(j.JobNotes, c.Item))
                return false;

            return DateMatches(j, c.DateType, from, to);
        }

        private static bool ShowMatches(Job j, JobShowFilter show) => show switch
        {
            JobShowFilter.OpenJobs => j.JobStatus != JobStatus.Closed && j.JobStatus != JobStatus.Cancelled,
            JobShowFilter.CompletedJobs => j.JobStatus == JobStatus.Closed,
            JobShowFilter.CancelledJobs => j.JobStatus == JobStatus.Cancelled,
            JobShowFilter.WithAppointment => j.Appointments.Any(a => !a.IsCancelled),
            JobShowFilter.WithoutAppointment => !j.Appointments.Any(a => !a.IsCancelled),
            JobShowFilter.NoTechnician => j.AssignedTech is null,
            JobShowFilter.BalanceDue => j.JobStatus != JobStatus.Cancelled && j.Billing.Balance > 0,
            _ => true
        };

        // the From / To range is applied to ONE kind of date: the one chosen in the dropdown
        private static bool DateMatches(Job j, JobSearchDateType type, DateTime? from, DateTime? to)
        {
            if (!from.HasValue && !to.HasValue) return true;

            if (type == JobSearchDateType.AppointmentDate)      // real appointment records, cancelled ones ignored
                return j.Appointments.Any(a => !a.IsCancelled && InRange(a.AppointmentDate, from, to));

            DateTime value = type switch
            {
                JobSearchDateType.DateCreated => j.Audit.CreatedAt,
                JobSearchDateType.LastUpdated => j.Audit.LastUpdatedAt,
                _ => j.JobDate
            };
            return InRange(value, from, to);
        }

        private static bool InRange(DateTime value, DateTime? from, DateTime? to) =>
            (!from.HasValue || value.Date >= from.Value) && (!to.HasValue || value.Date <= to.Value);

        private static DateTime SortDate(Job j, JobSearchDateType type) => type switch
        {
            JobSearchDateType.AppointmentDate => j.Appointments.LastOrDefault(a => !a.IsCancelled)?.AppointmentDate ?? DateTime.MinValue,
            JobSearchDateType.DateCreated => j.Audit.CreatedAt,
            JobSearchDateType.LastUpdated => j.Audit.LastUpdatedAt,
            _ => j.JobDate
        };

        // partial, case-insensitive text match; an empty search text matches everything
        private static bool Has(string? value, string? term) =>
            string.IsNullOrWhiteSpace(term) || (value ?? string.Empty).Contains(term.Trim(), StringComparison.OrdinalIgnoreCase);

        // phones also match on the digits alone, so "0917 123" finds "0917-123-4567"
        private static bool PhoneHas(string? stored, string? term)
        {
            if (string.IsNullOrWhiteSpace(term)) return true;
            if (Has(stored, term)) return true;

            string digits = new string(term.Where(char.IsDigit).ToArray());
            return digits.Length > 0 && new string((stored ?? string.Empty).Where(char.IsDigit).ToArray()).Contains(digits);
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
}