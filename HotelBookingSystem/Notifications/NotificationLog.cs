using System;
using System.Collections.Generic;

namespace HotelsManager
{
    public class NotificationLog
    {
        private readonly List<NotificationLogEntry> _entries = new List<NotificationLogEntry>();

        public IReadOnlyList<NotificationLogEntry> Entries => _entries;

        public void Add(NotificationLogEntry entry)
        {
            _entries.Add(entry ?? throw new ArgumentNullException(nameof(entry)));
        }

        public void Clear()
        {
            _entries.Clear();
        }
    }
}
