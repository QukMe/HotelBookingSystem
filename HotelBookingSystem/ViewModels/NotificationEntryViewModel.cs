using System;

namespace HotelsManager.ViewModels
{
    public class NotificationEntryViewModel
    {
        public NotificationEntryViewModel(NotificationLogEntry entry)
        {
            Entry = entry ?? throw new ArgumentNullException(nameof(entry));
        }

        public NotificationLogEntry Entry { get; }
        public string ChannelText => Entry.Channel switch
        {
            NotificationType.Email => "Email",
            NotificationType.SMS => "SMS",
            NotificationType.Push => "Push",
            _ => Entry.Channel.ToString()
        };

        public string EventText => Entry.Message.Event switch
        {
            BookingEvent.Created => "Создание",
            BookingEvent.Confirmed => "Подтверждение",
            BookingEvent.Cancelled => "Отмена",
            _ => Entry.Message.Event.ToString()
        };

        public string Subject => Entry.Message.Subject;
        public string Text => Entry.Message.Text;
        public string Recipient => Entry.Message.Recipient;
        public string SentAtText => DisplayFormat.Moment(Entry.SentAt);
        public bool IsEmail => Entry.Channel == NotificationType.Email;
        public bool IsSms => Entry.Channel == NotificationType.SMS;
        public bool IsPush => Entry.Channel == NotificationType.Push;
    }
}
