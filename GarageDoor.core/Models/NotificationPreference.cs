using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Domain.Models
{
    public class NotificationPreference
    {
        public int NotifId { get; set; }
        public bool SmsEnabled { get;  set; } = true;
        public bool EmailEnabled { get;  set; }

        public void SetNotifPref(bool smsEnabled, bool emailEnabled)
        {
            SmsEnabled = smsEnabled;
            EmailEnabled = emailEnabled;
        }

        public string GetNotifPref() =>
            $"SMS: {(SmsEnabled ? "on" : "off")} | Email: {(EmailEnabled ? "on" : "off")}";
    }
}
