using System;
using System.Collections.Generic;

namespace HotelsManager
{
    public class NotificationManager
    {
        private readonly List<INotification> _subscriptions = new List<INotification>();

        public IReadOnlyList<INotification> Subscriptions => _subscriptions;

        public void Subscribe(INotification notification)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            if (!_subscriptions.Contains(notification))
            {
                _subscriptions.Add(notification);
            }
        }

        public bool Unsubscribe(INotification notification)
        {
            if (notification is null)
            {
                throw new ArgumentNullException(nameof(notification));
            }

            return _subscriptions.Remove(notification);
        }

        public int Notify(NotificationMessage message)
        {
            if (message is null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            var sent = 0;

            foreach (var subscription in _subscriptions.ToArray())
            {
                if (subscription.Send(message))
                {
                    sent++;
                }
            }

            return sent;
        }
    }
}
