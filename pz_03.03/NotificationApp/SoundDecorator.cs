using System;

namespace NotificationApp
{
    public class SoundDecorator : BaseNotification
    {
        public SoundDecorator(INotification wrappedNotification) : base(wrappedNotification) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"🔊 Воспроизведен звуковой сигнал для: {message}");
        }
    }
}
