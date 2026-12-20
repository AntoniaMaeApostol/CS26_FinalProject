using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class JobActivityLog
    {
        public int LogId { get; set; }
        public string ActionType { get;  set; } = string.Empty;
        public string ActionDescription { get;  set; } = string.Empty;
        public DateTime ActionDateTime { get;  set; } = DateTime.Now;
        public string PreviousValue { get;  set; } = string.Empty;
        public string NewValue { get;  set; } = string.Empty;
        public User PerformedBy { get;  set; } = null!;

        public JobActivityLog() { }

        // recordActivity() from the UML = creating this object (Job does it automatically)
        public JobActivityLog(string actionType, string actionDescription, string previousValue,
                                string newValue, User performedBy)
        {
            ActionType = Guard.NotEmpty(actionType, nameof(actionType));
            ActionDescription = actionDescription ?? string.Empty;
            PreviousValue = previousValue ?? string.Empty;
            NewValue = newValue ?? string.Empty;
            PerformedBy = Guard.NotNull(performedBy, nameof(performedBy));
        }

        public string GetActivityDetails() =>
            $"{ActionDateTime:g} | {PerformedBy.FullName} | {ActionType}: {ActionDescription} ({PreviousValue} -> {NewValue})";
    }
}
