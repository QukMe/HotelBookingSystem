using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelsManager.Tests
{
    public class NotificationTests
    {
        [Fact]
        public void Subscribe_AddsChannelOnlyOnce()
        {
            var manager = new NotificationManager();
            var channel = new RecordingNotification();

            manager.Subscribe(channel);
            manager.Subscribe(channel);

            Assert.Single(manager.Subscriptions);
        }

        [Fact]
        public void Unsubscribe_RemovesChannel()
        {
            var manager = new NotificationManager();
            var channel = new RecordingNotification();
            manager.Subscribe(channel);

            var removed = manager.Unsubscribe(channel);

            Assert.True(removed);
            Assert.Empty(manager.Subscriptions);
            Assert.False(manager.Unsubscribe(channel));
        }

        [Fact]
        public void Notify_SendsMessageToAllChannels()
        {
            var manager = new NotificationManager();
            var first = new RecordingNotification();
            var second = new RecordingNotification { Result = false };
            manager.Subscribe(first);
            manager.Subscribe(second);

            var message = new NotificationMessage(
                BookingEvent.Created,
                "Бронирование создано",
                "Текст уведомления",
                "guest@example.com");

            var sent = manager.Notify(message);

            Assert.Equal(1, sent);
            Assert.Single(first.Messages);
            Assert.Single(second.Messages);
            Assert.Same(message, first.Messages[0]);
        }

        [Fact]
        public void Notify_RejectsNullMessage()
        {
            var manager = new NotificationManager();

            Assert.Throws<ArgumentNullException>(() => manager.Notify(null!));
        }

        [Fact]
        public void Subscribe_RejectsNullChannel()
        {
            var manager = new NotificationManager();

            Assert.Throws<ArgumentNullException>(() => manager.Subscribe(null!));
            Assert.Throws<ArgumentNullException>(() => manager.Unsubscribe(null!));
        }

        [Theory]
        [InlineData(NotificationType.Email)]
        [InlineData(NotificationType.SMS)]
        [InlineData(NotificationType.Push)]
        public void Channel_LogsSentMessageWithItsType(NotificationType type)
        {
            var log = new NotificationLog();
            INotification channel = CreateChannel(type, log);
            var message = new NotificationMessage(
                BookingEvent.Confirmed,
                "Бронирование подтверждено",
                "Текст",
                "guest@example.com");

            var result = channel.Send(message);

            Assert.True(result);
            var entry = Assert.Single(log.Entries);
            Assert.Equal(type, entry.Channel);
            Assert.Same(message, entry.Message);
        }

        [Fact]
        public void NotificationMessage_TrimsFields()
        {
            var message = new NotificationMessage(
                BookingEvent.Cancelled,
                "  Тема  ",
                "  Текст  ",
                "  guest@example.com  ");

            Assert.Equal("Тема", message.Subject);
            Assert.Equal("Текст", message.Text);
            Assert.Equal("guest@example.com", message.Recipient);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void NotificationMessage_RejectsEmptySubject(string subject)
        {
            Assert.Throws<ArgumentException>(() => new NotificationMessage(
                BookingEvent.Created, subject, "Текст", "guest@example.com"));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void NotificationMessage_RejectsEmptyText(string text)
        {
            Assert.Throws<ArgumentException>(() => new NotificationMessage(
                BookingEvent.Created, "Тема", text, "guest@example.com"));
        }

        [Fact]
        public void NotificationLog_CanBeCleared()
        {
            var log = new NotificationLog();
            var message = new NotificationMessage(
                BookingEvent.Created, "Тема", "Текст", "guest@example.com");
            log.Add(new NotificationLogEntry(NotificationType.Email, message));

            log.Clear();

            Assert.Empty(log.Entries);
        }

        [Fact]
        public void NotificationType_ContainsAdditionalPushChannel()
        {
            Assert.Contains(NotificationType.Push, Enum.GetValues<NotificationType>());
        }

        private static INotification CreateChannel(NotificationType type, NotificationLog log)
        {
            return type switch
            {
                NotificationType.Email => new EmailNotification(log),
                NotificationType.SMS => new SMSNotification(log),
                NotificationType.Push => new PushNotification(log),
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }

        private class RecordingNotification : INotification
        {
            public NotificationType Type => NotificationType.Email;
            public bool Result { get; set; } = true;
            public List<NotificationMessage> Messages { get; } = new List<NotificationMessage>();

            public bool Send(NotificationMessage message)
            {
                Messages.Add(message);
                return Result;
            }
        }
    }
}
