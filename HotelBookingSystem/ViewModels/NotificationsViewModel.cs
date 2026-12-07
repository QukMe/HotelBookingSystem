using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HotelsManager.ViewModels
{
    public class NotificationsViewModel : PageViewModel
    {
        private readonly AppServices _services;
        private NotificationChannelOption _selectedChannel;
        private string _summaryText = string.Empty;

        public NotificationsViewModel(AppServices services)
            : base("Уведомления", "Журнал событий бронирования")
        {
            _services = services ?? throw new ArgumentNullException(nameof(services));

            ChannelOptions = new List<NotificationChannelOption>
            {
                new NotificationChannelOption("Все каналы", null),
                new NotificationChannelOption("Email", NotificationType.Email),
                new NotificationChannelOption("SMS", NotificationType.SMS),
                new NotificationChannelOption("Push", NotificationType.Push)
            };

            _selectedChannel = ChannelOptions[0];
            Entries = new ObservableCollection<NotificationEntryViewModel>();
            Refresh();
        }

        public IReadOnlyList<NotificationChannelOption> ChannelOptions { get; }
        public ObservableCollection<NotificationEntryViewModel> Entries { get; }

        public NotificationChannelOption SelectedChannel
        {
            get => _selectedChannel;
            set
            {
                if (value is null)
                {
                    return;
                }

                if (SetProperty(ref _selectedChannel, value))
                {
                    Refresh();
                }
            }
        }

        public string SummaryText
        {
            get => _summaryText;
            private set => SetProperty(ref _summaryText, value);
        }

        public bool IsEmpty => Entries.Count == 0;

        public void Refresh()
        {
            var allEntries = _services.NotificationLog.Entries;
            var filter = SelectedChannel.Value;

            Entries.Clear();

            foreach (var entry in allEntries
                         .Where(entry => filter is null || entry.Channel == filter.Value)
                         .OrderByDescending(entry => entry.SentAt))
            {
                Entries.Add(new NotificationEntryViewModel(entry));
            }

            SummaryText = filter is null
                ? $"Всего уведомлений: {Entries.Count}"
                : $"Показано: {Entries.Count} из {allEntries.Count}";

            OnPropertyChanged(nameof(IsEmpty));
        }
    }
}
