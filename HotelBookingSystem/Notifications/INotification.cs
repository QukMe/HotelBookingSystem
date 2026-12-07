namespace HotelsManager
{
    public interface INotification
    {
        NotificationType Type { get; }

        bool Send(NotificationMessage message);
    }
}
