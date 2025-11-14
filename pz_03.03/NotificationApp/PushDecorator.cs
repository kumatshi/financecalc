using System;

namespace NotificationApp
{
    public class PushDecorator : BaseNotification
    {
        public PushDecorator(INotification wrappedNotification) : base(wrappedNotification) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"🔔 Отправлено Push-уведомление: {message}");
        }
    }
}
