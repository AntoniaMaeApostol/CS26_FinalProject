using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public Job Job { get;  set; } = null!;
        public DateTime AppointmentDate { get;  set; }
        public TimeSpan StartTime { get;  set; }
        public TimeSpan EndTime { get;  set; }
        public bool IsCancelled { get;  set; }

        public Appointment() { }

        public  Appointment(Job job, DateTime date, TimeSpan start, TimeSpan end)
        {
            Job = Guard.NotNull(job, nameof(job));
            if (date.Date < DateTime.Today)
                throw new ArgumentException("An appointment cannot be in the past.", nameof(date));
            SetTimes(date, start, end);
        }

        public bool CheckTimeConflict(Appointment other) =>
            !IsCancelled && !other.IsCancelled &&
            AppointmentDate.Date == other.AppointmentDate.Date &&
            StartTime < other.EndTime && other.StartTime < EndTime;

        public bool CheckAvailability(Technician tech) =>
            Guard.NotNull(tech, nameof(tech)).IsFreeAt(AppointmentDate, StartTime, EndTime, this);

        public string GetTimeRange()
        {
            string start = StartTime.ToString(@"hh\:mm");
            string end = EndTime.ToString(@"hh\:mm");
            return start + " - " + end;
        }

        internal void UpdateApp(DateTime date, TimeSpan start, TimeSpan end)
        {
            if (IsCancelled) throw new InvalidOperationException("A cancelled appointment cannot be changed.");
            SetTimes(date, start, end);
        }

        internal void CancelApp() => IsCancelled = true;

        private void SetTimes(DateTime date, TimeSpan start, TimeSpan end)
        {
            if (end <= start) throw new ArgumentException("The end time must be after the start time.");
            AppointmentDate = date.Date;
            StartTime = start;
            EndTime = end;
        }
    }
}
