using System;
using System.Globalization;
namespace NotificationApp.Models
{
    public class Notification
    {
        public string message { get; set; } = "";
        public DateTime Sentdate { get; set; } = DateTime.Now;
        public Notification(string message)
        {
            this.message = message;
            Sentdate = DateTime.Now;
        }
    }
}