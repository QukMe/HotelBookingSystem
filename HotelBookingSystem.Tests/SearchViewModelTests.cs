using System;
using System.Linq;
using HotelsManager.ViewModels;

namespace HotelsManager.Tests
{
    public class SearchViewModelTests
    {
        private readonly SearchViewModel _viewModel = new SearchViewModel(new AppServices());

        [Fact]
        public void Constructor_ShowsAllAvailableRooms()
        {
            Assert.True(_viewModel.HasSearched);
            Assert.NotEmpty(_viewModel.Results);
            Assert.All(_viewModel.Results, card => Assert.True(card.IsAvailable));
            Assert.False(_viewModel.IsEmpty);
        }

        [Fact]
        public void Search_FiltersByRoomType()
        {
            _viewModel.SelectedType = _viewModel.RoomTypeOptions.Single(
                option => option.Value == RoomType.Family);

            _viewModel.SearchCommand.Execute(null);

            Assert.NotEmpty(_viewModel.Results);
            Assert.All(_viewModel.Results, card => Assert.Equal(RoomType.Family, card.Room.Type));
        }

        [Fact]
        public void Search_FiltersByCapacity()
        {
            _viewModel.GuestsText = "5";

            _viewModel.SearchCommand.Execute(null);

            Assert.NotEmpty(_viewModel.Results);
            Assert.All(_viewModel.Results, card => Assert.True(card.Room.Capacity >= 5));
        }

        [Fact]
        public void Search_FiltersByMaximumPrice()
        {
            _viewModel.MaxPriceText = "200";

            _viewModel.SearchCommand.Execute(null);

            Assert.NotEmpty(_viewModel.Results);
            Assert.All(_viewModel.Results, card => Assert.True(card.Room.BasePrice <= 200m));
        }

        [Fact]
        public void Search_WithDates_CalculatesStayTotal()
        {
            _viewModel.CheckIn = new DateTimeOffset(DateTime.Today.AddDays(20));
            _viewModel.CheckOut = new DateTimeOffset(DateTime.Today.AddDays(22));

            _viewModel.SearchCommand.Execute(null);

            Assert.NotEmpty(_viewModel.Results);
            Assert.All(_viewModel.Results, card =>
            {
                Assert.True(card.HasStay);
                Assert.Equal(2, card.Price!.Nights);
                Assert.Contains("Br", card.TotalText);
            });
        }

        [Fact]
        public void Search_ReturnsEmptyStateWhenNothingMatches()
        {
            _viewModel.MaxPriceText = "100";

            _viewModel.SearchCommand.Execute(null);

            Assert.Empty(_viewModel.Results);
            Assert.True(_viewModel.IsEmpty);
            Assert.False(_viewModel.HasResults);
        }

        [Fact]
        public void Search_ValidatesGuestsAndPrice()
        {
            _viewModel.GuestsText = "ноль";

            _viewModel.SearchCommand.Execute(null);

            Assert.True(_viewModel.HasValidationMessage);
            Assert.False(_viewModel.HasSearched);
            Assert.Empty(_viewModel.Results);
        }

        [Fact]
        public void Search_ValidatesDateRange()
        {
            _viewModel.CheckIn = new DateTimeOffset(DateTime.Today.AddDays(-1));
            _viewModel.CheckOut = new DateTimeOffset(DateTime.Today.AddDays(1));

            _viewModel.SearchCommand.Execute(null);

            Assert.True(_viewModel.HasValidationMessage);
        }

        [Fact]
        public void Search_RequiresBothDates()
        {
            _viewModel.CheckIn = new DateTimeOffset(DateTime.Today.AddDays(1));

            _viewModel.SearchCommand.Execute(null);

            Assert.True(_viewModel.HasValidationMessage);
            Assert.Contains("обе даты", _viewModel.ValidationMessage);
        }

        [Fact]
        public void Reset_ClearsFiltersAndRestoresResults()
        {
            _viewModel.GuestsText = "5";
            _viewModel.MaxPriceText = "100";

            _viewModel.ResetCommand.Execute(null);

            Assert.Equal(string.Empty, _viewModel.GuestsText);
            Assert.Equal(string.Empty, _viewModel.MaxPriceText);
            Assert.Null(_viewModel.CheckIn);
            Assert.Null(_viewModel.CheckOut);
            Assert.NotEmpty(_viewModel.Results);
        }

        [Fact]
        public void BookRoomCommand_SelectsRoomAndShowsMessage()
        {
            var card = _viewModel.Results.First();

            _viewModel.BookRoomCommand.Execute(card);

            Assert.Same(card, _viewModel.SelectedRoom);
            Assert.True(_viewModel.HasSelectedRoom);
            Assert.Contains(card.RoomNumber, _viewModel.ActionMessage);
        }

        [Fact]
        public void DisplayFormat_UsesBelarusianRubles()
        {
            var text = DisplayFormat.Money(540m);

            Assert.Contains("Br", text);
            Assert.Contains("540", text);
        }

        [Fact]
        public void DashboardAndRoomCards_UseBelarusianRubles()
        {
            var services = new AppServices();
            var dashboard = new DashboardViewModel(services);
            var rooms = new RoomsViewModel(services);

            Assert.Contains("Br", dashboard.RevenueText);
            Assert.All(rooms.Rooms, card => Assert.Contains("Br", card.PriceText));
            Assert.NotEmpty(dashboard.UpcomingBookings);
        }
    }
}
