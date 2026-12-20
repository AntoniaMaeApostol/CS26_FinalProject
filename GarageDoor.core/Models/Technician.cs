using GarageDoor.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace GarageDoor.Domain.Models
{
    public class Technician : User
    {
        private readonly List<Job> _assignedJobs = new();

        public int TechnicianId => UserId;
        public Availability Availability { get;  set; } = Availability.Available;
        public string TechColor { get;  set; } = "#808080";
        public override Role Role => Role.Technician;

        public Technician() { }

        public Technician(string fullName, string email, string phoneNum, string username,
                          string passwordHash, string techColor = "#808080")
            : base(fullName, email, phoneNum, username, passwordHash)
        {
            SetTechColor(techColor);
        }

        public override string GetDashboardName() => "Technician Schedule";

        public IReadOnlyList<Job> ViewAssignedJobs() => _assignedJobs
            .Where(j => j.JobStatus != JobStatus.Closed && j.JobStatus != JobStatus.Cancelled)
            .ToList();

        public IReadOnlyList<Appointment> ViewSchedule() => ViewAssignedJobs()
            .SelectMany(j => j.Appointments)
            .Where(a => !a.IsCancelled)
            .OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime)
            .ToList();

        // 'ignore' lets an appointment be checked against everything except itself (used when rescheduling)
        public bool IsFreeAt(DateTime date, TimeSpan start, TimeSpan end, Appointment? ignore = null) =>
            Availability != Availability.OffDuty &&
            !ViewSchedule().Any(a => a != ignore && a.AppointmentDate.Date == date.Date &&
                                     a.StartTime < end && start < a.EndTime);

        public void UpdateAvailability(Availability availability) => Availability = availability;

        public void SetTechColor(string color)
        {
            if (!Regex.IsMatch(color ?? string.Empty, "^#[0-9A-Fa-f]{6}$"))
                throw new ArgumentException("Color must be a hex value like #FF8800.", nameof(color));
            TechColor = color!.ToUpper();
        }

        public string ViewTechDetails() =>
            $"{FullName} | {Availability} | Color {TechColor} | Open jobs: {ViewAssignedJobs().Count}";

        public void AssignJob(Job job) { if (!_assignedJobs.Contains(job)) _assignedJobs.Add(job); }
        public void UnassignJob(Job job) => _assignedJobs.Remove(job);
    }
}
