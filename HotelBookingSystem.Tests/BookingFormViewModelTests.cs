using System;
using System.Linq;
using HotelsManager.ViewModels;

namespace HotelsManager.Tests
{
    public class BookingFormViewModelTests
    {
        [Fact]
        public void CreateCommand_IsDisabledUntilFormIsValid()
        {
            var form = CreateForm(out _);

            Assert.False(form.CanCreate);
            Assert.False(form.CreateCommand.CanExecute(null));

            form.GuestName = "Иван Петров";
            Assert.False(form.CanCreate);

            form.GuestEmail = "ivan@example.com";
            Assert.True(form.CanCreate);
            Assert.True(form.CreateCommand.CanExecute(null));
        }

        [Fact]
        public void InvalidEmail_DisablesCreateCommand()
        {
            var form = CreateForm(out _);

            form.GuestName = "Иван Петров";
            form.GuestEmail = "ivan.example.com";

            Assert.False(form.CanCreate);
            Assert.False(form.CreateCommand.CanExecute(null));
        }

        [Fact]
        public void DatesInThePast_DisableCreateCommand()
        {
            var form = CreateForm(out _);

            form.GuestName = "Иван Петров";
            form.GuestEmail = "ivan@example.com";
            form.CheckIn = new DateTimeOffset(DateTime.Today.AddDays(-2));
            form.CheckOut = new DateTimeOffset(DateTime.Today.AddDays(-1));

            Assert.False(form.CanCreate);
            Assert.Null(form.Price);
        }

        [Fact]
        public void ChangingDiscount_RecalculatesTotal()
        {
            var form = CreateForm(out _);
            form.GuestName = "Иван Петров";
            form.GuestEmail = "ivan@example.com";
            form.CheckIn = new DateTimeOffset(DateTime.Today.AddDays(30));
            form.CheckOut = new DateTimeOffset(DateTime.Today.AddDays(37));

            var regularTotal = form.Price!.Total;

            form.SelectedDiscountStrategy = form.DiscountStrategies
                .Single(strategy => strategy is LongStayDiscountStrategy);

            Assert.True(form.Price!.Total < regularTotal);
            Assert.Contains("Br", form.TotalText);
        }

        [Fact]
        public void CreateCommand_CreatesBookingAndRaisesEvent()
        {
            var form = CreateForm(out var services);
            Booking? created = null;
            form.Created += booking => created = booking;

            form.GuestName = "Иван Петров";
            form.GuestEmail = "ivan@example.com";

            var bookingCount = services.HotelManager.Bookings.Count;
            form.CreateCommand.Execute(null);

            Assert.NotNull(created);
            Assert.Equal(bookingCount + 1, services.HotelManager.Bookings.Count);
            Assert.Contains(created, services.HotelManager.Bookings);
            Assert.False(services.HotelManager.IsRoomAvailableFor(
                created!.Room,
                created.CheckIn,
                created.CheckOut));
        }

        [Fact]
        public void OccupiedRoom_DisablesCreateCommand()
        {
            var form = CreateForm(out var services);
            var checkIn = DateTime.Today.AddDays(20);
            var checkOut = DateTime.Today.AddDays(23);

            form.CheckIn = new DateTimeOffset(checkIn);
            form.CheckOut = new DateTimeOffset(checkOut);
            form.GuestName = "Иван Петров";
            form.GuestEmail = "ivan@example.com";

            services.BookingService.CreateBooking(
                form.Room.Room,
                "Пётр Иванов",
                checkIn,
                checkOut,
                new RegularPriceStrategy(),
                new NoDiscountStrategy(),
                "petr@example.com");

            Assert.False(form.CanCreate);
            Assert.False(form.CreateCommand.CanExecute(null));
        }

        [Fact]
        public void MainWindow_OpensFormFromSearchAndNavigatesAfterCreation()
        {
            var viewModel = new MainWindowViewModel(new AppServices());
            var search = Assert.IsType<SearchViewModel>(viewModel.Sections[2].Page);
            var card = search.Results.First();

            search.BookRoomCommand.Execute(card);

            Assert.True(viewModel.HasActiveBookingForm);
            var form = Assert.IsType<BookingFormViewModel>(viewModel.ActiveBookingForm);

            form.GuestName = "Иван Петров";
            form.GuestEmail = "ivan@example.com";
            form.CreateCommand.Execute(null);

            Assert.False(viewModel.HasActiveBookingForm);
            Assert.Equal("Бронирования", viewModel.CurrentPage.Title);
            Assert.True(viewModel.HasSuccessMessage);
            Assert.Contains("Бронь создана", viewModel.SuccessMessage);
        }

        [Fact]
        public void MainWindow_CancelClosesForm()
        {
            var viewModel = new MainWindowViewModel(new AppServices());
            var search = Assert.IsType<SearchViewModel>(viewModel.Sections[2].Page);

            search.BookRoomCommand.Execute(search.Results.First());
            viewModel.ActiveBookingForm!.CancelCommand.Execute(null);

            Assert.False(viewModel.HasActiveBookingForm);
            Assert.False(viewModel.HasSuccessMessage);
        }

        private static BookingFormViewModel CreateForm(out AppServices services)
        {
            services = new AppServices();
            var room = services.HotelManager.Rooms.Single(item => item.RoomNumber == "102");
            var card = new RoomCardViewModel(room, true);

            return new BookingFormViewModel(
                services,
                card,
                new DateTimeOffset(DateTime.Today.AddDays(20)),
                new DateTimeOffset(DateTime.Today.AddDays(23)));
        }
    }
}
