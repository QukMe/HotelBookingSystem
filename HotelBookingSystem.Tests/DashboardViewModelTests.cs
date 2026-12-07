using System.Linq;
using HotelsManager.ViewModels;

namespace HotelsManager.Tests
{
    public class DashboardViewModelTests
    {
        [Fact]
        public void Refresh_CalculatesStatusCountsAndOccupancy()
        {
            var services = new AppServices();
            var viewModel = new DashboardViewModel(services);

            Assert.Equal(12, viewModel.TotalRooms);
            Assert.Equal(2, viewModel.ConfirmedBookings);
            Assert.Equal(1, viewModel.CreatedBookings);
            Assert.Equal(0, viewModel.CancelledBookings);
            Assert.Equal(3, viewModel.OccupiedRooms);
            Assert.Equal("3 из 12", viewModel.OccupiedRoomsText);
            Assert.Equal(4, viewModel.RoomTypeStats.Count);

            var standard = viewModel.RoomTypeStats.Single(stat => stat.TypeName == "Стандарт");
            Assert.Equal(4, standard.TotalRooms);
            Assert.Equal(1, standard.OccupiedRooms);
            Assert.Equal(25, standard.OccupancyPercent);

            var suite = viewModel.RoomTypeStats.Single(stat => stat.TypeName == "Люкс");
            Assert.Equal(2, suite.TotalRooms);
            Assert.Equal(0, suite.OccupiedRooms);
        }

        [Fact]
        public void Refresh_UpdatesAfterBookingCancellation()
        {
            var services = new AppServices();
            var viewModel = new DashboardViewModel(services);
            var revenueBefore = viewModel.Revenue;
            var booking = services.HotelManager.Bookings.Single(
                item => item.Status == BookingStatus.Created);

            services.BookingService.Cancel(booking);
            viewModel.Refresh();

            Assert.Equal(0, viewModel.CreatedBookings);
            Assert.Equal(1, viewModel.CancelledBookings);
            Assert.Equal(2, viewModel.ActiveBookings);
            Assert.Equal(2, viewModel.OccupiedRooms);
            Assert.True(viewModel.Revenue < revenueBefore);
        }

        [Fact]
        public void MainWindow_ConfirmUpdatesDashboardAndNotificationJournal()
        {
            var viewModel = new MainWindowViewModel(new AppServices());
            var bookings = Assert.IsType<BookingsViewModel>(viewModel.Sections[3].Page);
            var dashboard = Assert.IsType<DashboardViewModel>(viewModel.Sections[0].Page);
            var notifications = Assert.IsType<NotificationsViewModel>(viewModel.Sections[4].Page);

            var created = bookings.Bookings.Single(card => card.IsCreated);
            bookings.SelectedBooking = created;
            var confirmedBefore = dashboard.ConfirmedBookings;
            var notificationsBefore = notifications.Entries.Count;

            bookings.ConfirmCommand.Execute(null);

            Assert.Equal(confirmedBefore + 1, dashboard.ConfirmedBookings);
            Assert.Equal(0, dashboard.CreatedBookings);
            Assert.Equal(notificationsBefore + 3, notifications.Entries.Count);
        }
    }
}
