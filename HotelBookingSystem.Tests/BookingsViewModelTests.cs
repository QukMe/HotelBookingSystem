using System;
using System.Linq;
using HotelsManager.ViewModels;

namespace HotelsManager.Tests
{
    public class BookingsViewModelTests
    {
        [Fact]
        public void Constructor_SelectsBookingAndShowsDetails()
        {
            var viewModel = new BookingsViewModel(new AppServices());

            Assert.Equal(3, viewModel.Bookings.Count);
            Assert.True(viewModel.HasSelectedBooking);
            Assert.NotNull(viewModel.SelectedBooking);
            Assert.Contains("Номер", viewModel.SelectedBooking!.RoomText);
            Assert.Contains("Br", viewModel.SelectedBooking.TotalText);
            Assert.Contains("Создана:", viewModel.SelectedBooking.CreatedText);
        }

        [Fact]
        public void StatusFilter_ShowsOnlyMatchingBookings()
        {
            var services = new AppServices();
            var viewModel = new BookingsViewModel(services);

            viewModel.SelectedStatusFilter = viewModel.StatusFilters
                .Single(option => option.Value == BookingStatus.Confirmed);

            Assert.NotEmpty(viewModel.Bookings);
            Assert.All(viewModel.Bookings, card => Assert.True(card.IsConfirmed));
            Assert.Equal(
                services.HotelManager.Bookings.Count(booking => booking.Status == BookingStatus.Confirmed),
                viewModel.Bookings.Count);
            Assert.Contains("Показано", viewModel.SummaryText);
        }

        [Fact]
        public void ConfirmCommand_ChangesStatusAndAddsNotifications()
        {
            var services = new AppServices();
            var viewModel = new BookingsViewModel(services);
            var created = viewModel.Bookings.Single(card => card.IsCreated);
            viewModel.SelectedBooking = created;

            var changed = false;
            viewModel.BookingsChanged += () => changed = true;
            var notificationsBefore = services.NotificationLog.Entries.Count;

            Assert.True(viewModel.ConfirmCommand.CanExecute(null));
            viewModel.ConfirmCommand.Execute(null);

            Assert.True(changed);
            Assert.Equal(BookingStatus.Confirmed, created.Booking.Status);
            Assert.Equal(notificationsBefore + 3, services.NotificationLog.Entries.Count);
            Assert.True(viewModel.ActionMessageIsSuccess);
            Assert.Contains("подтверждена", viewModel.ActionMessage);
        }

        [Fact]
        public void CancelCommand_ChangesStatusAndAddsNotifications()
        {
            var services = new AppServices();
            var viewModel = new BookingsViewModel(services);
            var created = viewModel.Bookings.Single(card => card.IsCreated);
            viewModel.SelectedBooking = created;

            var notificationsBefore = services.NotificationLog.Entries.Count;

            Assert.True(viewModel.CancelCommand.CanExecute(null));
            viewModel.CancelCommand.Execute(null);

            Assert.Equal(BookingStatus.Cancelled, created.Booking.Status);
            Assert.Equal(notificationsBefore + 3, services.NotificationLog.Entries.Count);
            Assert.True(created.Booking.Room.IsAvailable);
            Assert.Contains("отменена", viewModel.ActionMessage);
        }

        [Fact]
        public void Commands_AreDisabledForFinalStates()
        {
            var services = new AppServices();
            var viewModel = new BookingsViewModel(services);
            var created = viewModel.Bookings.Single(card => card.IsCreated);
            viewModel.SelectedBooking = created;

            viewModel.CancelCommand.Execute(null);

            Assert.False(viewModel.ConfirmCommand.CanExecute(null));
            Assert.False(viewModel.CancelCommand.CanExecute(null));
        }

        [Fact]
        public void EmptyFilter_ShowsEmptyState()
        {
            var viewModel = new BookingsViewModel(new AppServices());

            viewModel.SelectedStatusFilter = viewModel.StatusFilters
                .Single(option => option.Value == BookingStatus.Cancelled);

            Assert.Empty(viewModel.Bookings);
            Assert.True(viewModel.IsEmpty);
            Assert.False(viewModel.HasSelectedBooking);
            Assert.Equal("Показано: 0 из 3", viewModel.SummaryText);
        }
    }
}
