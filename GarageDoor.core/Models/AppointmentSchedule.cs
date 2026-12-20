using GarageDoor.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class AppointmentSchedule
    {
        private readonly List<Appointment> _appointments;

        public int ScheduleId { get; set; }
        public CalendarView CalendarView { get;  set; } = CalendarView.Daily;
        public DateTime SelectedDate { get;  set; } = DateTime.Today;

        public AppointmentSchedule(IEnumerable<Appointment> appointments)
        {
            _appointments = (appointments ?? throw new ArgumentNullException(nameof(appointments)))
                .Where(a => !a.IsCancelled).ToList();
        }

        public IReadOnlyList<Appointment> DisplayCalendar(CalendarView view, DateTime date)
        {
            CalendarView = view;
            SelectedDate = date.Date;
            return view switch
            {
                CalendarView.Daily => ViewDailySched(),
                CalendarView.Weekly => ViewWeeklySched(),
                _ => ViewMonthlySched()
            };
        }

        public IReadOnlyList<Appointment> ViewDailySched() => Sorted(a => a.AppointmentDate.Date == SelectedDate);

        public IReadOnlyList<Appointment> ViewWeeklySched()
        {
            DateTime monday = SelectedDate.AddDays(-(((int)SelectedDate.DayOfWeek + 6) % 7));
            DateTime sunday = monday.AddDays(6);
            return Sorted(a => a.AppointmentDate.Date >= monday && a.AppointmentDate.Date <= sunday);
        }

        public IReadOnlyList<Appointment> ViewMonthlySched() =>
            Sorted(a => a.AppointmentDate.Year == SelectedDate.Year && a.AppointmentDate.Month == SelectedDate.Month);

        public IReadOnlyList<Appointment> FilterByTech(Technician tech) =>
            _appointments.Where(a => a.Job.AssignedTech == tech)
                         .OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime).ToList();

        public string DisplayTechColor(Technician tech) => tech.TechColor;

        private IReadOnlyList<Appointment> Sorted(Func<Appointment, bool> filter) => _appointments
            .Where(filter).OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime).ToList();
    }
}
