using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class Report
    {
        public int ReportId { get; set; }
        public string ReportTitle { get;  set; } = string.Empty;
        public string ReportType { get;  set; } = string.Empty;
        public DateTime StartDate { get;  set; }
        public DateTime EndDate { get;  set; }
        public DateTime DateGenerated { get;  set; } = DateTime.Now;

        public Report() { }

        public Report(string reportTitle, string reportType, DateTime startDate, DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
                throw new ArgumentException("The end date cannot be before the start date.", nameof(endDate));
            ReportTitle = Guard.NotEmpty(reportTitle, nameof(reportTitle));
            ReportType = Guard.NotEmpty(reportType, nameof(reportType));
            StartDate = startDate.Date;
            EndDate = endDate.Date;
        }

        public bool IncludesDate(DateTime date) => date.Date >= StartDate && date.Date <= EndDate;
        public string GetDateRangeText() => $"{StartDate:d} - {EndDate:d}";
        public void MarkGenerated() => DateGenerated = DateTime.Now;
    }
}
