using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Interfaces
{
    public interface INotificationSender
    {
        void SendSms(string phoneNumber, string message);
        void SendEmail(string email, string message);
    }
}
