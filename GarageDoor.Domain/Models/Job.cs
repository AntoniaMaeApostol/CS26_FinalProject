using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class Job
    {
        private readonly List<Appointment> _appointments = new();
        private readonly List<PaymentRecord> _paymentRecords = new();
        private readonly List<JobActivityLog> _activityLogs = new();

        public int JobId { get; set; }
        public string CompanyName { get;  set; } = string.Empty;
        public DateTime JobDate { get;  set; } = DateTime.Today;
        public JobDescription JobDescription { get;  set; }
        public string JobNotes { get;  set; } = string.Empty;
        public JobStatus JobStatus { get;  set; } = JobStatus.Pending;
        public AdSource AdSource { get;  set; }

        public Customer Customer { get;  set; } = null!;
        public Technician? AssignedTech { get;  set; }
        public JobBilling Billing { get;  set; } = null!;
        public JobAudit Audit { get;  set; } = null!;
        public NotificationPreference NotificationPreference { get;  set; } = null!;
        public JobCancellation? Cancellation { get;  set; }

        public IReadOnlyList<Appointment> Appointments => _appointments;
        public IReadOnlyList<PaymentRecord> PaymentRecords => _paymentRecords;

        public Job() { }

        public Job(Customer customer, JobDescription description, AdSource adSource, User createdBy,
                   string companyName = "", string notes = "")
        {
            Guard.NotNull(customer, nameof(customer));
            Guard.NotNull(createdBy, nameof(createdBy));
            if (createdBy.Role == Role.Technician)
                throw new InvalidOperationException("Technicians cannot create jobs.");

            Customer = customer;
            JobDescription = description;
            AdSource = adSource;
            CompanyName = (companyName ?? string.Empty).Trim();
            JobNotes = (notes ?? string.Empty).Trim();
            Billing = new JobBilling();
            Audit = new JobAudit(createdBy);
            NotificationPreference = new NotificationPreference();

            customer.AddJob(this);
            Log("JobCreated", $"Job created for {customer.CustomerName}", "", JobStatus.ToString(), createdBy);
        }

        // used only by the data layer when it loads a job from the database
        public void RestoreChildren(IEnumerable<Appointment> appointments, IEnumerable<PaymentRecord> payments,
                                      IEnumerable<JobActivityLog> logs)
        {
            foreach (var appointment in appointments) { appointment.Job = this; _appointments.Add(appointment); }
            _paymentRecords.AddRange(payments);
            _activityLogs.AddRange(logs);
        }

        // ---------- details ----------
        public string GetJobDetails() =>
            $"Job #{JobId} | {JobDescription} | {JobStatus} | {Customer.CustomerName} | {JobDate:d} | Tech: {AssignedTech?.FullName ?? "Unassigned"}";

        public string GetJobNotes() => JobNotes;

        // every field that really changed gets its own history entry with the previous and the new value
        public void SetJobDetails(string companyName, DateTime jobDate, JobDescription description,
                                  AdSource adSource, string notes, User actor)
        {
            EnsureOpen();
            Guard.NotNull(actor, nameof(actor));

            string newCompany = (companyName ?? string.Empty).Trim();
            string newNotes = (notes ?? string.Empty).Trim();
            DateTime newDate = jobDate.Date;

            var changes = new List<(string Field, string Previous, string New)>();
            if (CompanyName != newCompany) changes.Add(("Company", CompanyName, newCompany));
            if (JobDate != newDate) changes.Add(("Job date", JobDate.ToString("d"), newDate.ToString("d")));
            if (JobDescription != description) changes.Add(("Job description", JobDescription.ToString(), description.ToString()));
            if (AdSource != adSource) changes.Add(("Ad source", AdSource.ToString(), adSource.ToString()));
            if (JobNotes != newNotes) changes.Add(("Job notes", JobNotes, newNotes));
            if (changes.Count == 0) return;                       // nothing changed: no history entry, "last updated" stays as it was

            CompanyName = newCompany;
            JobDate = newDate;
            JobDescription = description;
            AdSource = adSource;
            JobNotes = newNotes;

            Audit.SetLastUpdatedBy(actor);
            foreach (var (field, previous, next) in changes)
                Log("JobEdited", $"{field} changed", previous, next, actor);
        }

        // updates this job's customer and records each changed customer field in this job's history
        public void UpdateCustomerDetails(string customerName, string phoneNumber, string address, string city,
                                          string state, string zipCode, string country, string email, string phone2,
                                          User actor)
        {
            Guard.NotNull(actor, nameof(actor));
            Customer c = Customer;

            string[] fields = { "Customer name", "Phone", "Phone 2", "Email", "Address", "City", "State", "Zip", "Country" };
            string[] before = { c.CustomerName, c.PhoneNumber, c.Phone2, c.Email, c.Address, c.City, c.State, c.ZipCode, c.Country };

            c.UpdateCustomer(customerName, phoneNumber, address, city, state, zipCode, country, email, phone2, c.CrossStreet);

            string[] after = { c.CustomerName, c.PhoneNumber, c.Phone2, c.Email, c.Address, c.City, c.State, c.ZipCode, c.Country };

            bool changed = false;
            for (int i = 0; i < fields.Length; i++)
            {
                if (before[i] == after[i]) continue;
                Log("CustomerEdited", $"{fields[i]} changed", before[i], after[i], actor);
                changed = true;
            }
            if (changed) Audit.SetLastUpdatedBy(actor);
        }

        // ---------- status ----------
        public void UpdateJobStatus(JobStatus newStatus, User actor)
        {
            Guard.NotNull(actor, nameof(actor));
            if (newStatus == JobStatus) return;
            if (newStatus == JobStatus.Cancelled)
                throw new InvalidOperationException("Use Cancel() so a reason is recorded.");
            if (!IsValidTransition(JobStatus, newStatus))
                throw new InvalidOperationException($"A job cannot go from {JobStatus} to {newStatus}.");
            if (newStatus == JobStatus.Scheduled && AssignedTech is null)
                throw new InvalidOperationException("Assign a technician before dispatching.");

            JobStatus previous = JobStatus;
            JobStatus = newStatus;
            Audit.SetLastUpdatedBy(actor);
            Log("StatusChanged", "Job status changed", previous.ToString(), newStatus.ToString(), actor);
        }

        private static bool IsValidTransition(JobStatus current, JobStatus next) => (current, next) switch
        {
            (JobStatus.Pending, JobStatus.Scheduled) => true,
            (JobStatus.Scheduled, JobStatus.Pending) => true,
            (JobStatus.Scheduled, JobStatus.Scheduled) => true,
            (JobStatus.Scheduled, JobStatus.InProgress) => true,
            (JobStatus.InProgress, JobStatus.Closed) => true,
            _ => false
        };

        public void Cancel(string reason, User actor)
        {
            EnsureOpen();
            Guard.NotNull(actor, nameof(actor));

            Cancellation = new JobCancellation(reason, actor);
            JobStatus previous = JobStatus;
            JobStatus = JobStatus.Cancelled;
            foreach (var appointment in _appointments) appointment.CancelApp();

            Audit.SetLastUpdatedBy(actor);
            Log("JobCancelled", reason, previous.ToString(), JobStatus.Cancelled.ToString(), actor);
        }

        // ---------- technician ----------
        public Technician? GetAssignedTech() => AssignedTech;

        public void SetAssignedTech(Technician tech, User actor)
        {
            EnsureOpen();
            Guard.NotNull(tech, nameof(tech));
            Guard.NotNull(actor, nameof(actor));
            if (tech == AssignedTech) return;
            if (tech.Availability == Availability.Unavailable)
                throw new InvalidOperationException($"{tech.FullName} is unavailable.");
            if (_appointments.Any(a => !a.IsCancelled && !a.CheckAvailability(tech)))
                throw new InvalidOperationException($"{tech.FullName} has a conflicting appointment.");

            string previous = AssignedTech?.FullName ?? "Unassigned";
            AssignedTech?.UnassignJob(this);
            AssignedTech = tech;
            tech.AssignJob(this);

            Audit.SetLastUpdatedBy(actor);
            Log("TechAssigned", "Technician assigned", previous, tech.FullName, actor);
        }

        // ---------- appointments ----------
        public Appointment ScheduleAppointment(DateTime date, TimeSpan start, TimeSpan end, User actor)
        {
            EnsureOpen();
            Guard.NotNull(actor, nameof(actor));

            var appointment = new Appointment(this, date, start, end);
            if (AssignedTech is not null && !appointment.CheckAvailability(AssignedTech))
                throw new InvalidOperationException("The assigned technician is not available at that time.");

            _appointments.Add(appointment);
            if (JobStatus == JobStatus.Pending) JobStatus = JobStatus.Scheduled;

            Audit.SetLastUpdatedBy(actor);
            Log("AppointmentScheduled", "Appointment scheduled", "",
                $"{appointment.AppointmentDate:d} {appointment.GetTimeRange()}", actor);
            return appointment;
        }

        public void RescheduleAppointment(Appointment appointment, DateTime date, TimeSpan start, TimeSpan end, User actor)
        {
            EnsureOpen();
            Guard.NotNull(actor, nameof(actor));
            if (!_appointments.Contains(appointment))
                throw new ArgumentException("That appointment does not belong to this job.", nameof(appointment));

            string before = $"{appointment.AppointmentDate:d} {appointment.GetTimeRange()}";
            var (oldDate, oldStart, oldEnd) = (appointment.AppointmentDate, appointment.StartTime, appointment.EndTime);

            appointment.UpdateApp(date, start, end);
            if (AssignedTech is not null && !appointment.CheckAvailability(AssignedTech))
            {
                appointment.UpdateApp(oldDate, oldStart, oldEnd);
                throw new InvalidOperationException("The assigned technician is not available at that time.");
            }

            Audit.SetLastUpdatedBy(actor);
            Log("AppointmentRescheduled", "Appointment rescheduled", before,
                $"{appointment.AppointmentDate:d} {appointment.GetTimeRange()}", actor);
        }

        public void CancelAppointment(Appointment appointment, User actor)
        {
            EnsureOpen();
            Guard.NotNull(actor, nameof(actor));
            if (!_appointments.Contains(appointment))
                throw new ArgumentException("That appointment does not belong to this job.", nameof(appointment));

            appointment.CancelApp();
            Audit.SetLastUpdatedBy(actor);
            Log("AppointmentCancelled", "Appointment cancelled",
                $"{appointment.AppointmentDate:d} {appointment.GetTimeRange()}", "", actor);
        }

        // ---------- billing, invoice, payments ----------
        public void UpdateBilling(decimal laborCost, decimal partsCost, decimal additionalCharges, User actor)
        {
            if (JobStatus == JobStatus.Cancelled) throw new InvalidOperationException("The job is cancelled.");
            Guard.NotNull(actor, nameof(actor));
            string before = Billing.GetPaymentSummary();

            Billing.UpdateBillingDetails(laborCost, partsCost, additionalCharges);
        

            Audit.SetLastUpdatedBy(actor);
            Log("BillingUpdated", "Billing details updated", before, Billing.GetPaymentSummary(), actor);
        }

        public PaymentRecord RecordPayment(decimal amount, PaymentMethod method, string referenceNumber,
                                           string notes, User actor)
        {
            if (JobStatus == JobStatus.Cancelled) throw new InvalidOperationException("The job is cancelled.");
            Guard.NotNull(actor, nameof(actor));

            var payment = new PaymentRecord(amount, method, referenceNumber, notes);
            _paymentRecords.Add(payment);

            Audit.SetLastUpdatedBy(actor);
            Log("PaymentRecorded", $"Payment of {amount:N2} recorded ({method})", "", PaymentStatus.Pending.ToString(), actor);
            return payment;
        }

        public void ConfirmPayment(PaymentRecord payment, User actor)
        {
            Guard.NotNull(payment, nameof(payment));
            Guard.NotNull(actor, nameof(actor));
            if (!_paymentRecords.Contains(payment))
                throw new ArgumentException("That payment does not belong to this job.", nameof(payment));
            if (payment.PaymentStatus != PaymentStatus.Pending)
                throw new InvalidOperationException("Only pending payments can be confirmed.");
            if (!payment.VerifyPayment())
                throw new InvalidOperationException("Payment details are incomplete (reference number missing).");

            Billing.ApplyPayment(payment.AmountPaid);   // throws if it exceeds the balance
            payment.MarkCompleted();

            Audit.SetLastUpdatedBy(actor);
            Log("PaymentConfirmed", $"Payment of {payment.AmountPaid:N2} confirmed",
                PaymentStatus.Pending.ToString(), PaymentStatus.Completed.ToString(), actor);
        }

        // a job with money recorded on it is kept for the books: cancel it instead
        public void EnsureCanBeDeleted()
        {
            if (_paymentRecords.Count > 0)
                throw new InvalidOperationException("This job already has a payment, so it can't be deleted. Cancel it instead.");
        }

        // ---------- history ----------
        public List<JobActivityLog> GetActivityHistory() =>
            _activityLogs.OrderBy(l => l.ActionDateTime).ThenBy(l => l.LogId).ToList();

        private void Log(string actionType, string description, string previous, string next, User actor) =>
            _activityLogs.Add(new JobActivityLog(actionType, description, previous, next, actor));

        private void EnsureOpen()
        {
            if (JobStatus == JobStatus.Closed || JobStatus == JobStatus.Cancelled)
                throw new InvalidOperationException($"The job is {JobStatus} and can no longer be changed.");
        }


    }
}

