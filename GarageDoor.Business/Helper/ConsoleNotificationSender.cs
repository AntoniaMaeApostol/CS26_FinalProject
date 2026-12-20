using GarageDoor.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarageDoor.Business.Helper
{
    public class ConsoleNotificationSender: INotificationSender
    {
        public void SendSms(string phoneNumber, string message) => Console.WriteLine($"[SMS to {phoneNumber}] {message}");
        public void SendEmail(string email, string message) => Console.WriteLine($"[Email to {email}] {message}");
    }
}

