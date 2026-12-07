using System;

namespace HotelsManager
{
    public class NotificationMessage
    {
        public BookingEvent Event { get; }
        public string Subject { get; }
        public string Text { get; }
        public string Recipient { get; }
        public DateTime CreatedAt { get; }

        public NotificationMessage(
            BookingEvent bookingEvent,
            string subject,
            string text,
            string recipient,
            DateTime? createdAt = null)
        {
            if (string.IsNullOrWhiteSpace(subject))
            {
                throw new ArgumentException("Тема уведомления не может быть пустой.", nameof(subject));
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Текст уведомления не может быть пустым.", nameof(text));
            }

            Event = bookingEvent;
            Subject = subject.Trim();
            Text = text.Trim();
            Recipient = recipient?.Trim() ?? string.Empty;
            CreatedAt = createdAt ?? DateTime.Now;
        }
    }
}
