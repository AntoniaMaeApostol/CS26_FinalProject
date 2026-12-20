using GarageDoor.Business.Interfaces;
using GarageDoor.Business.Security;
using GarageDoor.Domain.Models;
using GarageDoor.Domain.Others;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Managers
{
    public class NotificationManager
    {
        private readonly IJobRepository _repo;
        private readonly INotificationSender _sender;
        private readonly Authorizer _auth;

        public NotificationManager(IJobRepository repo, INotificationSender sender, Authorizer auth)
        {
            _repo = Guard.NotNull(repo, nameof(repo));
            _sender = Guard.NotNull(sender, nameof(sender));
            _auth = Guard.NotNull(auth, nameof(auth));
        }

        public NotificationPreference GetPreference(int actingUserId, int jobId)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            return _repo.GetRequired(jobId).NotificationPreference;
        }

        public void UpdatePreference(int actingUserId, int jobId, bool smsEnabled, bool emailEnabled)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            Job job = _repo.GetRequired(jobId);
            job.NotificationPreference.SetNotifPref(smsEnabled, emailEnabled);
            _repo.Update(job);
        }

        public void SendNotification(int actingUserId, int jobId, string message)
        {
            _auth.Require(actingUserId, Authorizer.Staff);
            Guard.NotEmpty(message, nameof(message));

            Job job = _repo.GetRequired(jobId);
            NotificationPreference pref = job.NotificationPreference;
            Customer customer = job.Customer;

            if (pref.SmsEnabled) _sender.SendSms(customer.PhoneNumber, message);
            if (pref.EmailEnabled && customer.Email.Length > 0) _sender.SendEmail(customer.Email, message);
        }
    }
}
