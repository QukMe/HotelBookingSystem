using System.Linq;
using HotelsManager.ViewModels;

namespace HotelsManager.Tests
{
    public class NotificationsViewModelTests
    {
        [Fact]
        public void Constructor_ShowsAllNotificationsNewestFirst()
        {
            var services = new AppServices();
            var viewModel = new NotificationsViewModel(services);

            Assert.Equal(services.NotificationLog.Entries.Count, viewModel.Entries.Count);
            Assert.Equal(15, viewModel.Entries.Count);
            Assert.False(viewModel.IsEmpty);
            Assert.Contains("Всего уведомлений", viewModel.SummaryText);

            var dates = viewModel.Entries.Select(entry => entry.Entry.SentAt).ToList();
            Assert.Equal(dates.OrderByDescending(date => date), dates);
        }

        [Fact]
        public void ChannelFilter_ShowsOnlySelectedChannel()
        {
            var services = new AppServices();
            var viewModel = new NotificationsViewModel(services);

            viewModel.SelectedChannel = viewModel.ChannelOptions
                .Single(option => option.Value == NotificationType.Email);

            Assert.Equal(5, viewModel.Entries.Count);
            Assert.All(viewModel.Entries, entry => Assert.True(entry.IsEmail));
            Assert.All(viewModel.Entries, entry => Assert.Equal("Email", entry.ChannelText));
            Assert.Contains("Показано", viewModel.SummaryText);
        }

        [Fact]
        public void PushFilter_ShowsPushEntries()
        {
            var viewModel = new NotificationsViewModel(new AppServices());

            viewModel.SelectedChannel = viewModel.ChannelOptions
                .Single(option => option.Value == NotificationType.Push);

            Assert.Equal(5, viewModel.Entries.Count);
            Assert.All(viewModel.Entries, entry => Assert.True(entry.IsPush));
        }

        [Fact]
        public void Entry_ExposesChannelRecipientAndText()
        {
            var viewModel = new NotificationsViewModel(new AppServices());
            var entry = viewModel.Entries.First();

            Assert.False(string.IsNullOrWhiteSpace(entry.Subject));
            Assert.False(string.IsNullOrWhiteSpace(entry.Text));
            Assert.False(string.IsNullOrWhiteSpace(entry.Recipient));
            Assert.Contains(":", entry.SentAtText);
        }

        [Fact]
        public void Refresh_ShowsEmptyStateWhenLogIsCleared()
        {
            var services = new AppServices();
            var viewModel = new NotificationsViewModel(services);

            services.NotificationLog.Clear();
            viewModel.Refresh();

            Assert.Empty(viewModel.Entries);
            Assert.True(viewModel.IsEmpty);
            Assert.Equal("Всего уведомлений: 0", viewModel.SummaryText);
        }
    }
}
