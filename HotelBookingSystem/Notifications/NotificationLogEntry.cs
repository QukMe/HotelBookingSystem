using System;

namespace HotelsManager
{
    public class NotificationLogEntry
    {
        public NotificationType Channel { get; }
        public NotificationMessage Message { get; }
        public DateTime SentAt { get; }

        public NotificationLogEntry(NotificationType channel, NotificationMessage message, DateTime? sentAt = null)
        {
            Channel = channel;
            Message = message ?? throw new ArgumentNullException(nameof(message));
            SentAt = sentAt ?? DateTime.Now;
        }
    }
}
