using System;

namespace HotelsManager
{
    public class SMSNotification : INotification
    {
        private readonly NotificationLog _log;

        public SMSNotification(NotificationLog log)
        {
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public NotificationType Type => NotificationType.SMS;

        public bool Send(NotificationMessage message)
        {
            if (message is null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            Console.WriteLine($"📱 SMS для {message.Recipient}: {message.Text}");
            _log.Add(new NotificationLogEntry(Type, message));
            return true;
        }
    }
}
