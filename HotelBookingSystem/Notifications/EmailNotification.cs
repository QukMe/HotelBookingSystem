using System;

namespace HotelsManager
{
    public class EmailNotification : INotification
    {
        private readonly NotificationLog _log;

        public EmailNotification(NotificationLog log)
        {
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public NotificationType Type => NotificationType.Email;

        public bool Send(NotificationMessage message)
        {
            if (message is null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            Console.WriteLine($"📧 Email для {message.Recipient}: {message.Text}");
            _log.Add(new NotificationLogEntry(Type, message));
            return true;
        }
    }
}
