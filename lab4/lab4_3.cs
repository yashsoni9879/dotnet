using System;
using System.Collections.Generic;
using System.Text;

namespace lab4
{
    interface INotificationService
    {
        void Notification(string message);
    }
    class EmailNotification : INotificationService
    {
        public void Notification(string message)
        {
            Console.WriteLine("Email Notification: " + message);
        }
    }

    class SMSNotification : INotificationService
    {
        public void Notification(string message)
        {
            Console.WriteLine("SMS Notification: " + message);
        }
    }
}
