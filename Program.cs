using System;
using System.Reflection.Metadata;
using System.Transactions;
using NotificationApp.Models;
using NotificationSystem.Interfaces;
using NotificationSystem.Services;
namespace NotificationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Notification System ");
            Console.Write("Enter Your Name : ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Enter Your Email : ");
            string email = Console.ReadLine() ?? "";
            Console.Write("Enter Your Phone : ");
            string phone = Console.ReadLine()?? "";
            User user = new User(name, email, phone);
            Console.Write("Enter Your Message: ");
            string message = Console.ReadLine()?? "";
            Notification notification = new Notification(message);
            Console.WriteLine("Choose Notification Method: 1. Email 2. SMS");
            Console.Write("Enter Your Choice: ");
            int choice= Convert.ToInt32(Console.ReadLine());
            INotification notificationType = null;
            switch (choice)
            {
                case 1:
                    notificationType = new EmailNotification();
                    break;
                case 2:
                    notificationType = new SmsNotification();
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    return;
            }
            NotificationService service = new NotificationService();
            service.SendNotification(notificationType, user, notification);
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}