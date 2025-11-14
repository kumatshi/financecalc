using System;

namespace NotificationApp
{
    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"📧 Отправлено Email: {message}");
        }
    }
}
