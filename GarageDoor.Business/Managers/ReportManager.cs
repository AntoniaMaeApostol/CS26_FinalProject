using GarageDoor.Business.Interfaces;
using GarageDoor.Business.Security;
using GarageDoor.Domain.Enums;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers
{
    public class ReportManager
    {
        private readonly IJobRepository _jobs;
        private readonly IUserRepository _users;
        private readonly Authorizer _auth;

        public ReportManager(IJobRepository jobs, IUserRepository users, Authorizer auth)
        {
            _jobs = Guard.NotNull(jobs, nameof(jobs));
            _users = Guard.NotNull(users, nameof(users));
            _auth = Guard.NotNull(auth, nameof(auth));
        }

        public string GenerateJobReport(int actingUserId, DateTime startDate, DateTime endDate)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            Report report = NewReport("Job Report", "Job", startDate, endDate);

            var lines = _jobs.GetAll().Where(j => report.IncludesDate(j.JobDate))
                .GroupBy(j => j.JobStatus).OrderBy(g => g.Key)
                .Select(g => $"{g.Key}: {g.Count()}");
            return Format(report, lines);
        }

        public string GeneratePaymentReport(int actingUserId, DateTime startDate, DateTime endDate)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            Report report = NewReport("Payment Report", "Payment", startDate, endDate);
            var payments = CompletedPayments(report);

            var lines = new List<string> { $"Total collected: {payments.Sum(p => p.AmountPaid):N2}" };
            lines.AddRange(payments.GroupBy(p => p.PaymentMethod)
                                   .Select(g => $"{g.Key}: {g.Sum(p => p.AmountPaid):N2}"));
            return Format(report, lines);
        }

        public string GenerateInvoiceReport(int actingUserId, DateTime startDate, DateTime endDate)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            Report report = NewReport("Invoice Report", "Invoice", startDate, endDate);

            var lines = _jobs.GetAll().Select(j => j.Invoice).OfType<Invoice>()
                .Where(i => report.IncludesDate(i.InvoiceDate))
                .GroupBy(i => i.InvoiceStatus).OrderBy(g => g.Key)
                .Select(g => $"{g.Key}: {g.Count()}");
            return Format(report, lines);
        }

        public string GenerateTechnicianReport(int actingUserId, DateTime startDate, DateTime endDate)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            Report report = NewReport("Technician Report", "Technician", startDate, endDate);
            var jobs = _jobs.GetAll();

            var lines = _users.GetByRole(Role.Technician).OfType<Technician>().Select(t =>
            {
                var (assigned, completed) = TechCounts(t, jobs, report);
                return $"{t.FullName}: {Percentage(completed, assigned)}% closed ({completed}/{assigned})";
            });
            return Format(report, lines);
        }

        public decimal CalculateTotalPayments(int actingUserId, DateTime startDate, DateTime endDate)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            return CompletedPayments(NewReport("Payments", "Payment", startDate, endDate)).Sum(p => p.AmountPaid);
        }

        public decimal CalculateAverageTicket(int actingUserId, DateTime startDate, DateTime endDate)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            Report report = NewReport("Average Ticket", "Job", startDate, endDate);

            var totals = _jobs.GetAll()
                .Where(j => j.JobStatus == JobStatus.Closed && report.IncludesDate(j.JobDate))
                .Select(j => j.Billing.TotalAmount).ToList();
            return totals.Count == 0 ? 0 : Math.Round(totals.Average(), 2);
        }

        public decimal CalculateTechnicianClosedPercentage(int actingUserId, int technicianId, DateTime startDate, DateTime endDate)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            Report report = NewReport("Technician Closed", "Technician", startDate, endDate);

            var (assigned, completed) = TechCounts(_users.GetRequiredTechnician(technicianId), _jobs.GetAll(), report);
            return Percentage(completed, assigned);
        }

        public void ExportReport(int actingUserId, string reportText, string filePath)
        {
            _auth.Require(actingUserId, Authorizer.AdminOnly);
            Guard.NotEmpty(filePath, nameof(filePath));
            File.WriteAllText(filePath, reportText ?? string.Empty);
        }

        // ---------- helpers ----------
        private static Report NewReport(string title, string type, DateTime start, DateTime end)
        {
            var report = new Report(title, type, start, end);
            report.MarkGenerated();
            return report;
        }

        private static string Format(Report report, IEnumerable<string> lines) =>
            $"{report.ReportTitle} ({report.GetDateRangeText()}){Environment.NewLine}" +
            string.Join(Environment.NewLine, lines);

        private List<PaymentRecord> CompletedPayments(Report report) => _jobs.GetAll()
            .SelectMany(j => j.PaymentRecords)
            .Where(p => p.PaymentStatus == PaymentStatus.Completed && report.IncludesDate(p.PaymentDate))
            .ToList();

        private static (int Assigned, int Completed) TechCounts(Technician tech, IEnumerable<Job> jobs, Report report)
        {
            var assigned = jobs.Where(j => j.AssignedTech?.UserId == tech.UserId && report.IncludesDate(j.JobDate)).ToList();
            return (assigned.Count, assigned.Count(j => j.JobStatus == JobStatus.Closed));
        }

        private static decimal Percentage(int part, int whole) =>
            whole == 0 ? 0 : Math.Round(part * 100m / whole, 2);
    }
}
