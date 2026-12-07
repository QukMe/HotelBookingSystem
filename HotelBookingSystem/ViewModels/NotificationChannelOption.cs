namespace HotelsManager.ViewModels
{
    public class NotificationChannelOption
    {
        public NotificationChannelOption(string title, NotificationType? value)
        {
            Title = title;
            Value = value;
        }

        public string Title { get; }
        public NotificationType? Value { get; }
    }
}
