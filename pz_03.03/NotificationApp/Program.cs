using System;
using NotificationApp;

namespace NotificationApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("📢 Выберите уровень уведомлений:");
            Console.WriteLine("1. Только Email");
            Console.WriteLine("2. Email + SMS");
            Console.WriteLine("3. Email + SMS + Push");
            Console.WriteLine("4. Email + SMS + Push + Звук");
            Console.Write("Введите номер (1-4): ");
            int choice = int.Parse(Console.ReadLine());

            INotification notification = new EmailNotification();

            switch (choice)
            {
                case 2:
                    notification = new SmsDecorator(notification);
                    break;
                case 3:
                    notification = new SmsDecorator(notification);
                    notification = new PushDecorator(notification);
                    break;
                case 4:
                    notification = new SmsDecorator(notification);
                    notification = new PushDecorator(notification);
                    notification = new SoundDecorator(notification);
                    break;
                default:
                    break;
            }

            Console.Write("\nВведите текст уведомления: ");
            string message = Console.ReadLine();

            Console.WriteLine("\n📢 Отправка уведомления...");
            notification.Send(message);
        }
    }
}
