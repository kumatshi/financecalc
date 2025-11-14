using System;

namespace NotificationApp
{
    public class SmsDecorator : BaseNotification
    {
        public SmsDecorator(INotification wrappedNotification) : base(wrappedNotification) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"📱 Отправлено SMS: {message}");
        }
    }
}
