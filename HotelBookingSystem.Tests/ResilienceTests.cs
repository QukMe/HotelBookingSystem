using System;
using System.Linq;
using HotelsManager.ViewModels;

namespace HotelsManager.Tests
{
    public class ResilienceTests
    {
        [Fact]
        public void EmptyServices_ShowFriendlyEmptyStates()
        {
            var services = new AppServices(seedDemoData: false);

            var dashboard = new DashboardViewModel(services);
            var rooms = new RoomsViewModel(services);
            var bookings = new BookingsViewModel(services);
            var notifications = new NotificationsViewModel(services);

            Assert.Equal(0, dashboard.TotalRooms);
            Assert.Equal(0, dashboard.Revenue);
            Assert.Equal("0 из 0", dashboard.OccupiedRoomsText);
            Assert.False(dashboard.HasUpcomingBookings);

            Assert.Empty(rooms.Rooms);
            Assert.False(rooms.HasRooms);
            Assert.Contains("0", rooms.SummaryText);

            Assert.Empty(bookings.Bookings);
            Assert.True(bookings.IsEmpty);
            Assert.False(bookings.HasSelectedBooking);

            Assert.Empty(notifications.Entries);
            Assert.True(notifications.IsEmpty);
        }

        [Fact]
        public void ManyRooms_AreAllShownAndCounted()
        {
            var services = new AppServices(seedDemoData: false);

            for (var index = 1; index <= 24; index++)
            {
                var number = (100 + index).ToString();
                services.HotelManager.AddRoom((index % 3) switch
                {
                    0 => services.RoomFactory.CreateStandardRoom(number),
                    1 => services.RoomFactory.CreateDeluxeRoom(number),
                    _ => services.RoomFactory.CreateFamilyRoom(number)
                });
            }

            var rooms = new RoomsViewModel(services);

            Assert.Equal(24, rooms.Rooms.Count);
            Assert.True(rooms.HasRooms);
            Assert.Contains("24", rooms.SummaryText);
            Assert.Contains("24", services.HotelManager.GetStatusReport());
        }

        [Fact]
        public void LongGuestName_IsKeptIntactInBookingCard()
        {
            var services = new AppServices(seedDemoData: false);
            var room = services.RoomFactory.CreateStandardRoom("777");
            services.HotelManager.AddRoom(room);

            const string longName = "Александра-Екатерина Константинопольская-Смирнова";
            var booking = services.BookingService.CreateBooking(
                room,
                longName,
                DateTime.Today.AddDays(1),
                DateTime.Today.AddDays(3),
                new RegularPriceStrategy(),
                new NoDiscountStrategy(),
                "long@example.com");

            var card = new BookingCardViewModel(booking);

            Assert.Equal(longName, card.GuestName);
            Assert.Contains("Br", card.TotalText);
        }

        [Fact]
        public void UnexpectedError_ShowsMessageAndCanBeDismissed()
        {
            var viewModel = new MainWindowViewModel(new AppServices());

            viewModel.ShowUnexpectedError(new InvalidOperationException("Тестовый сбой"));

            Assert.True(viewModel.HasErrorMessage);
            Assert.Contains("Тестовый сбой", viewModel.ErrorMessage);
            Assert.Contains("Что-то пошло не так", viewModel.ErrorMessage);

            viewModel.DismissErrorCommand.Execute(null);

            Assert.False(viewModel.HasErrorMessage);
            Assert.Equal(string.Empty, viewModel.ErrorMessage);
        }

        [Fact]
        public void UnexpectedError_IgnoresNullException()
        {
            var viewModel = new MainWindowViewModel(new AppServices());

            viewModel.ShowUnexpectedError(null!);

            Assert.False(viewModel.HasErrorMessage);
        }
    }
}
