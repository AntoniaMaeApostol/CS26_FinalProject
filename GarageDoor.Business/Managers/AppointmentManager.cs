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
    public class AppointmentManager
    {
        private readonly IJobRepository _repo;
        private readonly Authorizer _auth;

        public AppointmentManager(IJobRepository repo, Authorizer auth)
        {
            _repo = Guard.NotNull(repo, nameof(repo));
            _auth = Guard.NotNull(auth, nameof(auth));
        }

        public Appointment ScheduleAppointment(int actingUserId, int jobId, DateTime date, TimeSpan start, TimeSpan end)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            Appointment appointment = job.ScheduleAppointment(date, start, end, actor);
            _repo.Update(job);
            return appointment;
        }

        public void RescheduleAppointment(int actingUserId, int jobId, int appointmentId,
                                          DateTime date, TimeSpan start, TimeSpan end)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.RescheduleAppointment(FindAppointment(job, appointmentId), date, start, end, actor);
            _repo.Update(job);
        }

        public void CancelAppointment(int actingUserId, int jobId, int appointmentId)
        {
            User actor = _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.CancelAppointment(FindAppointment(job, appointmentId), actor);
            _repo.Update(job);
        }

        // staff see everything (optionally for one technician); a technician sees only their own
        public IReadOnlyList<Appointment> GetSchedule(int actingUserId, CalendarView view, DateTime date,
                                                      int? technicianId = null)
        {
            User actor = _auth.Require(actingUserId);
            int? techFilter = actor.Role == Role.Technician ? actor.UserId : technicianId;

            var schedule = new AppointmentSchedule(_repo.GetAll().SelectMany(j => j.Appointments));
            IReadOnlyList<Appointment> items = schedule.DisplayCalendar(view, date);

            if (techFilter.HasValue)
                return items.Where(a => a.Job.AssignedTech?.UserId == techFilter.Value).ToList();
            return items;
        }

        // every appointment that is NOT cancelled and falls between two dates (inclusive), earliest first;
        // used by the Calendar, whose weeks start on Sunday and whose month grid needs an exact date range
        public IReadOnlyList<Appointment> GetAppointmentsBetween(int actingUserId, DateTime fromDate, DateTime toDate)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            DateTime from = fromDate.Date, to = toDate.Date;

            return _repo.GetAll()
                .SelectMany(j => j.Appointments)
                .Where(a => !a.IsCancelled && a.AppointmentDate.Date >= from && a.AppointmentDate.Date <= to)
                .DistinctBy(a => a.AppointmentId)                    // one entry per appointment, never duplicates
                .OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime)
                .ToList();
        }

        private static Appointment FindAppointment(Job job, int appointmentId) =>
            job.Appointments.FirstOrDefault(a => a.AppointmentId == appointmentId)
            ?? throw new KeyNotFoundException($"Appointment {appointmentId} was not found on this job.");

    }
}

